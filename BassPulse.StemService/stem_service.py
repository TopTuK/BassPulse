import os
import logging
import torch

from demucs.pretrained import get_model
from demucs.apply import apply_model
from demucs.audio import AudioFile, save_audio

logger = logging.getLogger(__name__)

class StemService:
    def __init__(self):
        self.model = None
        self.bass_source_index = -1

        self.device = "cuda" if torch.cuda.is_available() else "cpu"

    def load_model(self):
        """Load the Demucs model"""
        try:
            self.model = get_model("htdemucs")
            self.model.to(self.device)

            self.bass_source_index = self.model.sources.index("bass")
            logger.info(f"Demucs model loaded successfully on {self.device}")
        except Exception as e:
            logger.error(f"Error loading Demucs model: {e}")
            raise

    def process_audio(self, audio_path: str)  -> tuple[str, str]:
        """
        Process audio file using Demucs to extract bass stem
        Returns the path to the processed bass stem
        """

        try:
            # Load audio file
            wav = AudioFile(audio_path).read(streams=0, samplerate=44100, channels=2)
            ref = wav.mean(0)
            wav = (wav - ref.mean()) / ref.std()

            # Process with Demucs
            sources = apply_model(self.model, wav[None], device=self.device)[0]
            sources = sources * ref.std() + ref.mean()

            # Get the bass stem (index 0 in the sources)
            bass_stem = sources[self.bass_source_index]

            # Generate output path
            input_dir = os.path.dirname(audio_path)
            input_filename = os.path.splitext(os.path.basename(audio_path))[0]
            stem_file_name = f"{input_filename}_bass.wav"
            output_path = os.path.join(input_dir, stem_file_name)

            # Save the bass stem
            save_audio(bass_stem, output_path, samplerate=44100)

            return output_path, stem_file_name
        except Exception as e:
            logger.error(f"Error processing audio: {e}")
            raise