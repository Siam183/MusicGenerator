#if false
using System;
using System.IO;
using System.Linq;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Common;
using Melanchall.DryWetMidi.Interaction;
using MeltySynth;
using NAudio.Wave;
using MusicGenerator.Web.Helpers;
using MusicGenerator.Web.Helpers.Music;
using MusicGenerator.Web.Services.Interfaces;

namespace MusicGenerator.Web.Services.Implementations;

public class MidiMusicGenerator : IMusicGenerator
{
    // Simple wrapper that reuses the RenderedMusicGenerator implementation.
    public byte[] GeneratePreview(long seed, int page, int index)
    {
        var impl = new RenderedMusicGenerator();
        return impl.GeneratePreview(seed, page, index);
    }

{
    // Renders a deterministic preview for a given seed/page/index into a WAV byte array.
    public byte[] GeneratePreview(long seed, int page, int index)
    {
        // Compose deterministic musical data.
        int combinedSeed = SeedHelper.Combine(seed, page);
        var random = new Random(unchecked(combinedSeed + index));
        var composition = SongComposer.Compose(random);

        // Create MIDI file and three tracks: melody (ch.0), bass (ch.1), chords (ch.2).
        var midi = new Melanchall.DryWetMidi.Core.MidiFile();
        var melodyTrack = new TrackChunk();
        var bassTrack = new TrackChunk();
        var chordTrack = new TrackChunk();

        // Set tempo (meta event) on the first track.
        int microsecondsPerQuarter = 60000000 / Math.Max(20, composition.Tempo);
        melodyTrack.Events.Add(new SetTempoEvent(microsecondsPerQuarter));

        // Program change (patch) for instruments.
        // Melody: electric piano (0), Bass: acoustic bass (32), Chords: pad/strings (88)
        melodyTrack.Events.Add(new ProgramChangeEvent((SevenBitNumber)0) { Channel = (FourBitNumber)0 });
        bassTrack.Events.Add(new ProgramChangeEvent((SevenBitNumber)32) { Channel = (FourBitNumber)1 });
        chordTrack.Events.Add(new ProgramChangeEvent((SevenBitNumber)88) { Channel = (FourBitNumber)2 });

        // Build melody events (monophonic). Rhythm values are already in ticks (120/240/480).
        var melody = composition.Melody ?? new System.Collections.Generic.List<int>();
        var bass = composition.Bass ?? new System.Collections.Generic.List<int>();
        var chords = composition.Chords ?? new int[0][];
        var rhythm = composition.Rhythm ?? new int[0];

        // Melody: note on (delta 0), note off (delta = duration).
        for (int i = 0; i < melody.Count; i++)
        {
            int note = melody[i];
            uint dur = (uint)rhythm[i % rhythm.Length];

            var on = new NoteOnEvent((SevenBitNumber)note, (SevenBitNumber)100) { Channel = (FourBitNumber)0, DeltaTime = 0 };
            var off = new NoteOffEvent((SevenBitNumber)note, (SevenBitNumber)0) { Channel = (FourBitNumber)0, DeltaTime = dur };

            melodyTrack.Events.Add(on);
            melodyTrack.Events.Add(off);
        }

        // Bass: simple one-note-per-chord line.
        for (int i = 0; i < bass.Count; i++)
        {
            int note = bass[i];
            uint dur = (uint)rhythm[i % rhythm.Length];

            var on = new NoteOnEvent((SevenBitNumber)note, (SevenBitNumber)110) { Channel = (FourBitNumber)1, DeltaTime = 0 };
            var off = new NoteOffEvent((SevenBitNumber)note, (SevenBitNumber)0) { Channel = (FourBitNumber)1, DeltaTime = dur };

            bassTrack.Events.Add(on);
            bassTrack.Events.Add(off);
        }

        // Chords: play notes together for each chord entry.
        for (int i = 0; i < chords.Length; i++)
        {
            var chord = chords[i];
            if (chord == null || chord.Length == 0)
                continue;

            uint dur = (uint)rhythm[i % rhythm.Length];

            // NoteOn for all chord notes (first with DeltaTime=0, rest DeltaTime=0 so they play simultaneously)
            for (int n = 0; n < chord.Length; n++)
            {
                var on = new NoteOnEvent((SevenBitNumber)chord[n], (SevenBitNumber)90) { Channel = (FourBitNumber)2, DeltaTime = n == 0 ? 0u : 0u };
                chordTrack.Events.Add(on);
            }

            // NoteOff for all chord notes: first uses dur, others 0 to align times.
            for (int n = 0; n < chord.Length; n++)
            {
                var off = new NoteOffEvent((SevenBitNumber)chord[n], (SevenBitNumber)0) { Channel = (FourBitNumber)2, DeltaTime = n == 0 ? dur : 0u };
                chordTrack.Events.Add(off);
            }
        }

        // Add tracks to midi file.
        midi.Chunks.Add(melodyTrack);
        midi.Chunks.Add(bassTrack);
        midi.Chunks.Add(chordTrack);

        // Write MIDI to memory stream.
        using var midiStream = new MemoryStream();
        midi.Write(midiStream, true);
        midiStream.Position = 0;

        // Render MIDI to WAV using MeltySynth and NAudio.
        // Load SoundFont from output assets folder (copied to output by csproj).
        string sf2Path = Path.Combine(AppContext.BaseDirectory, "Assets", "GeneralUserGS.sf2");
        const int sampleRate = 44100;
        const int channels = 2;

        // Create synthesizer from the SF2 file path.
        var synth = new Synthesizer(sf2Path, sampleRate);        // Build a combined, time-ordered list of note events (absolute ticks).        var events = new System.Collections.Generic.List<(long tick, bool isOn, int channel, int note)>();        long GetEventsAbsoluteTicks(TrackChunk tc)        {            long abs = 0;            foreach (var e in tc.Events)            {                abs += e.DeltaTime;            }            return abs;        }        // Collect events from each track.        void CollectFromTrack(TrackChunk tc)        {            long abs = 0;            foreach (var e in tc.Events)            {                abs += e.DeltaTime;                if (e is NoteOnEvent no && no.Velocity > 0)                {                    events.Add((abs, true, no.Channel, no.NoteNumber));                }                else if (e is NoteOffEvent off)                {                    events.Add((abs, false, off.Channel, off.NoteNumber));                }                else if (e is NoteOnEvent no0 && no0.Velocity == 0)                {                    // Some files use NoteOn with velocity 0 as NoteOff.                    events.Add((abs, false, no0.Channel, no0.NoteNumber));                }            }        }        CollectFromTrack(melodyTrack);        CollectFromTrack(bassTrack);        CollectFromTrack(chordTrack);        if (events.Count == 0)        {            // Nothing to render; return empty WAV.            return Array.Empty<byte>();        }        events.Sort((a, b) => a.tick.CompareTo(b.tick));        // Determine ticks-per-quarter from MIDI file time division.        int ticksPerQuarter = 480;        if (midi.TimeDivision is TicksPerQuarterNoteTimeDivision td)            ticksPerQuarter = td.TicksPerQuarterNote;        double microsecondsPerTick = (double)microsecondsPerQuarter / ticksPerQuarter;        // Convert event ticks to frame indices.        var eventFrames = events.Select(ev => (frame: (long)Math.Round(ev.tick * microsecondsPerTick * sampleRate / 1_000_000.0), ev.isOn, ev.channel, ev.note)).ToArray();        long totalFrames = eventFrames.Last().frame + sampleRate; // extra second tail        // Render by walking through frames and invoking synth.NoteOn/NoteOff at the right frames.        const int framesBlock = 1024;        var outSamples = new System.Collections.Generic.List<float>();        var bufferFrames = framesBlock;        var bufferSamples = bufferFrames * channels;        var renderBuffer = new float[bufferSamples];        long currentFrame = 0;        int evtIndex = 0;        while (currentFrame < totalFrames)        {            long nextEvtFrame = evtIndex < eventFrames.Length ? eventFrames[evtIndex].frame : totalFrames;            long framesToNext = Math.Min(bufferFrames, Math.Max(0, nextEvtFrame - currentFrame));            if (framesToNext > 0)            {                int samplesToRender = (int)(framesToNext * channels);                int rendered = synth.Render(renderBuffer, 0, samplesToRender);                if (rendered > 0)                {                    for (int i = 0; i < rendered; i++) outSamples.Add(renderBuffer[i]);                }                currentFrame += framesToNext;            }            // Process all events scheduled for the current frame.            while (evtIndex < eventFrames.Length && eventFrames[evtIndex].frame <= currentFrame)            {                var e = eventFrames[evtIndex];                if (e.isOn)                    synth.NoteOn(e.channel, e.note, 100);                else                    synth.NoteOff(e.channel, e.note);                evtIndex++;            }            // If no events and not reached total, render a small block to advance.            if (framesToNext == 0 && (evtIndex < eventFrames.Length || currentFrame < totalFrames))            {                int samplesToRender = bufferSamples;                int rendered = synth.Render(renderBuffer, 0, samplesToRender);                if (rendered > 0)                {                    for (int i = 0; i < rendered; i++) outSamples.Add(renderBuffer[i]);                }                currentFrame += bufferFrames;            }        }        // Write float samples to WAV via NAudio.        using var outStream = new MemoryStream();        var waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, channels);        using (var writer = new WaveFileWriter(outStream, waveFormat))        {            writer.WriteSamples(outSamples.ToArray(), 0, outSamples.Count);            writer.Flush();        }        return outStream.ToArray();
    }
}
#endif
