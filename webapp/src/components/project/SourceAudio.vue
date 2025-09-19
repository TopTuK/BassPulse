<script setup>
import { ref, defineEmits, onBeforeMount } from 'vue'
import WavedAudio from '@/components/WavedAudio.vue'
import useProjectService from '@/services/projectService'
import useAudioService from '@/services/audioService'

const props = defineProps({
    projectId: {
        type: Number,
        required: true,
    },
})

const emit = defineEmits(['hasStemChanged', 'hasTabChanged'])

const projectService = useProjectService()
const audioService = useAudioService()

const isLoading = ref(false)

const webPath = ref(null)
const hasStem = ref(false)

const loadProject = async () => {
    isLoading.value = true

    try {
        console.log('ProjectView::loadProject: start load project with Id=', props.projectId)
        const prj = await projectService.getProjectById(props.projectId)
        
        console.log(`ProjectView::loadProject: loaded project Id=${prj.project.id} Title=${prj.project.title}`)
        console.log(`ProjectView::loadProject: project ${prj.project.id} HasStem=${prj.hasStem} HasTab=${prj.hasTab}`)

        webPath.value = prj.webPath

        if (prj.hasStem) {
            hasStem.value = prj.hasStem
            emit('hasStemChanged')
        }

        if (prj.hasTab) {
            emit('hasTabChanged')
        }
    }
    catch (error) {
        console.error('ProjectView::loadProject: EXCEPTION raised. ', error)
    }
    finally {
        isLoading.value = false
    }
}

const loadSourceAudio = async () => {
    isLoading.value = true
    try {
        const response = await projectService.getProjectSourceAudio(props.projectId)
        console.log('SourceAudio::loadSourceAudio: response: ', response)

        webPath.value = response.webPath
        hasStem.value = response.hasStem
    }
    catch (error) {
        console.error('SourceAudio::loadSourceAudio: exception: ', error)
    }
    finally {
        isLoading.value = false
    }
}

const isExtractingBassStem = ref(false)
const extractBassStem = async () => {
    isExtractingBassStem.value = true
    try {
        const taskId = await audioService.extractBassStem(props.projectId)
        console.log('SourceAudio::extractBassStem: taskId: ', taskId)
        emit('hasStemChanged', true)
    }
    catch (error) {
        console.error('SourceAudio::extractBassStem: exception: ', error)
        isExtractingBassStem.value = false
    }
}

onBeforeMount(async () => {
    await loadProject();
})
</script>

<template>
    <div class="flex flex-col">
        <div class="flex flex-row items-center justify-between">
            <div class="flex p-2">
                Source stem
            </div>
            <div class="flex flex-row gap-4 p-2">
                <va-button 
                    v-if="!hasStem"
                    @click="extractBassStem"
                    :disabled="isExtractingBassStem"
                >
                    Generate bass stem
                </va-button>
                
                <va-button @click="loadSourceAudio">
                    Reload
                </va-button>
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