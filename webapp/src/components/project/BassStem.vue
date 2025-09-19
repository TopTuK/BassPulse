<script setup>
import { ref, onBeforeMount } from 'vue'
import WavedAudio from '@/components/WavedAudio.vue'
import useAudioService from '@/services/audioService'

const props = defineProps({
    projectId: {
        type: Number,
        required: true,
    },
})

const audioService = useAudioService()

const isLoading = ref(false)
const webPath = ref(null)

const loadBassStem = async () => {
    isLoading.value = true
    try {
        const stemState = await audioService.getBassStem(props.projectId)
        console.log('BassStem::loadBassStem: response: ', stemState)
        webPath.value = stemState.webPath
    }
    catch (error) {
        console.error('BassStem::loadBassStem: exception: ', error)
    }
    finally {
        isLoading.value = false
    }
}

onBeforeMount(async () => {
    await loadBassStem();
})
</script>

<template>
    <div class="flex flex-col">
        <div class="flex flex-row items-center justify-between">
            <div class="flex p-2">
                Bass stem
            </div>
            
            <div class="flex flex-row gap-4 p-2">
                <div class="flex flex-row gap-4 p-2">
                    <va-button @click="loadBassStem">
                        Reload
                    </va-button>
                </div>
            </div>
        </div>

        <div class="flex flex-row items-center justify-center px-2">
            <div v-if="isLoading" class="flex">
                <va-progress-circle class="place-self-center" indeterminate />
            </div>

            <div v-else class="flex flex-row w-full">
                <div v-if="webPath" class="w-full">
                    <WavedAudio :webPath="webPath" />
                </div>

                <div v-else class="flex">
                    Error loading source stem
                </div>
            </div>
        </div>
    </div>
</template>