<script setup>
import { ref, shallowRef, computed, onMounted } from 'vue'
import { AudioPeaks } from 'vue-peaks';
import { v4 as uuidv4 } from 'uuid';

const props = defineProps({
  webPath: {
    type: String,
    required: true
  }
})

const audio = ref(null)
const isPlaying = ref(false)
const currentTime = ref('0:00')
const duration = ref('0:00')
const progress = ref(0)
const volume = ref(50)

const audioPeaks = shallowRef(null)
const peaksInstance = computed(() => audioPeaks.value?.peaksInstance);

const zoomViewId = ref(uuidv4())

const formatTime = (time) => {
  const minutes = Math.floor(time / 60)
  const seconds = Math.floor(time % 60)
  return `${minutes}:${seconds.toString().padStart(2, '0')}`
}

const togglePlay = () => {
  if (isPlaying.value) {
    audio.value.pause()
  } else {
    audio.value.play()
  }
  isPlaying.value = !isPlaying.value
}

const updateProgress = () => {
  const { currentTime: current, duration: total } = audio.value
  progress.value = (current / total) * 100
  currentTime.value = formatTime(current)
}

const setProgress = (value) => {
  const time = (value * audio.value.duration) / 100
  audio.value.currentTime = time
}

const setVolume = (value) => {
  audio.value.volume = value / 100
}

const zoomIn = () => {
  peaksInstance.value.zoom.zoomIn()
}

const zoomOut = () => {
  peaksInstance.value.zoom.zoomOut()
}

onMounted(() => {
  audio.value.addEventListener('loadedmetadata', () => {
    duration.value = formatTime(audio.value.duration)
  })

  audio.value.addEventListener('timeupdate', updateProgress)

  setVolume(volume.value)
})
</script>

<template>
    <div class="flex flex-col w-full gap-2 py-2">
        <div class="flex flex-row items-center space-x-4 gap-2 p-4 bg-gray-100 rounded-lg w-full">
            <audio id="sourceAudioId" ref="audio" :src="props.webPath"></audio>

            <va-button
                :icon="isPlaying ? 'pause' : 'play_arrow'"
                @click="togglePlay"
                class="min-w-[80px] flex-shrink-0"
            />

            <va-slider
                v-model="progress"
                @update:modelValue="setProgress"
                class="flex-grow min-w-0 my-2"
                color="primary"
            />

            <div class="flex items-center space-x-1 flex-shrink-0">
                <span class="text-sm font-medium">{{ currentTime }}</span>
                <span class="text-sm text-gray-500">/</span>
                <span class="text-sm font-medium">{{ duration }}</span>
            </div>

            <div class="flex items-center space-x-2 flex-shrink-0">
                <va-icon class="material-icons text-gray-600">volume_up</va-icon>
                <va-slider
                    v-model="volume"
                    @update:modelValue="setVolume"
                    class="w-24"
                    color="primary"
                />
            </div>
        </div>

        <div :id="zoomViewId" class="flex flex-row h-50 min-h-50 bg-blue-100">
            External zoomview
        </div>

        <AudioPeaks
            ref="audioPeaks"
            mediaElementId="sourceAudioId"
            :zoomviewElementId="zoomViewId"
        >
            <template #overview>
                <template />
            </template>

            <template #controls>
                <div class="flex flex-row items-center justify-center mx-4 gap-2">
                    <va-button class="flex" @click="zoomIn">
                        Zoom In
                    </va-button>

                    <va-button class="flex" @click="zoomOut">
                        Zoom Out
                    </va-button>
                </div>
            </template>
        </AudioPeaks>
    </div>
</template>