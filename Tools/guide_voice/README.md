# Bublinka's voice

1. `voicelist.py` lists every sentence of the game (`voice.json`: what the bubble shows, in lower case without the final mark → what is spoken).
2. The sentences are recorded in five long texts, one sentence on a line (ElevenLabs, voice "Julia – Young & Airy", model eleven_v4, language sk). The transcript of a recording gives the time of each word.
3. `dec.py` decodes the recordings, `cutw.py` cuts them at the pauses and evens out the loudness, `place.py` names the files for `GuideVoice.cs`.

The recordings are not in the repository. The game writes `no voice: …` to its log for a sentence without a recording.
The scripts expect a folder `julia` next to them (see the paths inside).
