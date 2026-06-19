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

namespace MusicGenerator.Web.Services.Implementations
{
    // New server-side music generator using MeltySynth to render WAV previews.
    public class RenderedMusicGenerator : IMusicGenerator
    {
        public byte[] GeneratePreview(long seed, int page, int index)
        {
            int combinedSeed = SeedHelper.Combine(seed, page);
            var random = new Random(unchecked(combinedSeed + index));
            var composition = SongComposer.Compose(random);

            var midi = new Melanchall.DryWetMidi.Core.MidiFile();
            var melodyTrack = new TrackChunk();
            var bassTrack = new TrackChunk();
            var chordTrack = new TrackChunk();

            int microsecondsPerQuarter = 60000000 / Math.Max(20, composition.Tempo);
            melodyTrack.Events.Add(new SetTempoEvent(microsecondsPerQuarter));

            melodyTrack.Events.Add(new ProgramChangeEvent((SevenBitNumber)0) { Channel = (FourBitNumber)0 });
            bassTrack.Events.Add(new ProgramChangeEvent((SevenBitNumber)32) { Channel = (FourBitNumber)1 });
            chordTrack.Events.Add(new ProgramChangeEvent((SevenBitNumber)88) { Channel = (FourBitNumber)2 });

            var melody = composition.Melody ?? new System.Collections.Generic.List<int>();
            var bass = composition.Bass ?? new System.Collections.Generic.List<int>();
            var chords = composition.Chords ?? new int[0][];
            var rhythm = composition.Rhythm ?? new int[0];

            for (int i = 0; i < melody.Count; i++)
            {
                int note = melody[i];
                uint dur = (uint)rhythm[i % rhythm.Length];
                melodyTrack.Events.Add(new NoteOnEvent((SevenBitNumber)note, (SevenBitNumber)100) { Channel = (FourBitNumber)0, DeltaTime = 0 });
                melodyTrack.Events.Add(new NoteOffEvent((SevenBitNumber)note, (SevenBitNumber)0) { Channel = (FourBitNumber)0, DeltaTime = dur });
            }

            for (int i = 0; i < bass.Count; i++)
            {
                int note = bass[i];
                uint dur = (uint)rhythm[i % rhythm.Length];
                bassTrack.Events.Add(new NoteOnEvent((SevenBitNumber)note, (SevenBitNumber)110) { Channel = (FourBitNumber)1, DeltaTime = 0 });
                bassTrack.Events.Add(new NoteOffEvent((SevenBitNumber)note, (SevenBitNumber)0) { Channel = (FourBitNumber)1, DeltaTime = dur });
            }

            for (int i = 0; i < chords.Length; i++)
            {
                var chord = chords[i];
                if (chord == null || chord.Length == 0) continue;
                uint dur = (uint)rhythm[i % rhythm.Length];
                for (int n = 0; n < chord.Length; n++)
                {
                    chordTrack.Events.Add(new NoteOnEvent((SevenBitNumber)chord[n], (SevenBitNumber)90) { Channel = (FourBitNumber)2, DeltaTime = n == 0 ? 0u : 0u });
                }
                for (int n = 0; n < chord.Length; n++)
                {
                    chordTrack.Events.Add(new NoteOffEvent((SevenBitNumber)chord[n], (SevenBitNumber)0) { Channel = (FourBitNumber)2, DeltaTime = n == 0 ? dur : 0u });
                }
            }

            midi.Chunks.Add(melodyTrack);
            midi.Chunks.Add(bassTrack);
            midi.Chunks.Add(chordTrack);

            // Determine time/ticks and convert to sample frames for synthesis.
            int sampleRate = 44100;
            int channels = 2;

            // Collect events with absolute ticks.
            var list = new System.Collections.Generic.List<(long tick, bool on, int ch, int note)>();
            void Collect(TrackChunk tc)
            {
                long abs = 0;
                foreach (var e in tc.Events)
                {
                    abs += e.DeltaTime;
                    if (e is NoteOnEvent no && no.Velocity > 0)
                        list.Add((abs, true, no.Channel, no.NoteNumber));
                    else if (e is NoteOffEvent off)
                        list.Add((abs, false, off.Channel, off.NoteNumber));
                    else if (e is NoteOnEvent no0 && no0.Velocity == 0)
                        list.Add((abs, false, no0.Channel, no0.NoteNumber));
                }
            }

            Collect(melodyTrack);
            Collect(bassTrack);
            Collect(chordTrack);

            if (list.Count == 0) return Array.Empty<byte>();
            list.Sort((a, b) => a.tick.CompareTo(b.tick));

            int ticksPerQuarter = 480;
            if (midi.TimeDivision is TicksPerQuarterNoteTimeDivision td2) ticksPerQuarter = td2.TicksPerQuarterNote;
            double microPerTick = (double)microsecondsPerQuarter / ticksPerQuarter;

            var frames = list.Select(ev => (frame: (long)Math.Round(ev.tick * microPerTick * sampleRate / 1_000_000.0), ev.on, ev.ch, ev.note)).ToArray();
            long totalFrames = frames.Last().frame + sampleRate; // 1s tail

            const int blockFrames = 1024;
            var synth = new Synthesizer(Path.Combine(AppContext.BaseDirectory, "Assets", "GeneralUserGS.sf2"), sampleRate);

            var outBuf = new System.Collections.Generic.List<float>();
            var left = new float[blockFrames];
            var right = new float[blockFrames];

            long curFrame = 0; int fi = 0;
            while (curFrame < totalFrames)
            {
                long nextFrame = fi < frames.Length ? frames[fi].frame : totalFrames;
                long framesTo = Math.Min(blockFrames, Math.Max(0, nextFrame - curFrame));
                if (framesTo > 0)
                {
                    synth.Render(left.AsSpan(), right.AsSpan());
                    int framesProduced = (int)Math.Min(framesTo, blockFrames);
                    for (int i = 0; i < framesProduced; i++)
                    {
                        outBuf.Add(left[i]);
                        outBuf.Add(right[i]);
                    }
                    curFrame += framesTo;
                }
                while (fi < frames.Length && frames[fi].frame <= curFrame)
                {
                    var e = frames[fi];
                    if (e.on) synth.NoteOn(e.ch, e.note, 100);
                    else synth.NoteOff(e.ch, e.note);
                    fi++;
                }
                if (framesTo == 0 && (fi < frames.Length || curFrame < totalFrames))
                {
                    synth.Render(left.AsSpan(), right.AsSpan());
                    int framesProduced = blockFrames;
                    for (int i = 0; i < framesProduced; i++)
                    {
                        outBuf.Add(left[i]);
                        outBuf.Add(right[i]);
                    }
                    curFrame += blockFrames;
                }
            }

            using var msOut = new MemoryStream();
            // Convert float samples (interleaved stereo) to 16-bit PCM little-endian.
            var floatSamples = outBuf.ToArray();
            var pcmBytes = new byte[floatSamples.Length * 2]; // 2 bytes per sample (Int16)
            for (int i = 0; i < floatSamples.Length; i++)
            {
                // Clamp to [-1, 1]
                float f = floatSamples[i];
                if (float.IsNaN(f)) f = 0f;
                if (f > 1f) f = 1f;
                if (f < -1f) f = -1f;

                short s = (short)Math.Round(f * short.MaxValue);
                pcmBytes[i * 2] = (byte)(s & 0xff);
                pcmBytes[i * 2 + 1] = (byte)((s >> 8) & 0xff);
            }

            var waveFormat16 = new WaveFormat(sampleRate, 16, channels);
            using (var w = new WaveFileWriter(msOut, waveFormat16))
            {
                w.Write(pcmBytes, 0, pcmBytes.Length);
                w.Flush();
            }

            return msOut.ToArray();
        }
    }
}
