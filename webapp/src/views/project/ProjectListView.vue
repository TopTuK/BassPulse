<script setup>
import { ref, /*computed,*/ onBeforeMount } from 'vue'
import { useRouter } from 'vue-router'
import useProjectService from '@/services/projectService'

const router = useRouter()

const projectService = useProjectService()

const isLoading = ref(false)
const isError = ref(false)
const projects = ref(null)

const loadProjects = async () => {
    isLoading.value = true
    isError.value = false

    try {
        console.log('loading projects')
        projects.value = await projectService.getUserProjects()

        console.log('Projects: ' + projects.value)
        if (!projects.value) {
            isError.value = true
        }
    }
    catch (error) {
        isError.value = true
        console.error('loading projects error: ' + error)
    }
    finally {
        isLoading.value = false
    }
}

const deleteProject = async (projectId) => {
    isLoading.value = true
    isError.value = false

    try {
        console.log('ProjectListView::deleteProject: deleting project with Id=', projectId)
        
        await projectService.deleteUserProject(projectId)
        console.log('ProjectListView::deleteProject: deleted project')

        projects.value = await projectService.getUserProjects()

        console.log('Projects: ' + projects.value)
        if (!projects.value) {
            isError.value = true
        }
    }
    catch (error) {
        isError.value = true
        console.error('deleting project error: ' + error)
    }
    finally {
        isLoading.value = false
    }
}

onBeforeMount(async () => {
    await loadProjects()
})
</script>

<template>
    <div v-if="isLoading" class="flex">
        {{ $t('projects.projects_loading_label_title') }}
    </div>

    <div v-else class="flex flex-col gap-4  m-5">
        <div class="flex flex-row gap-4">
            <div class="flex">
                <h1 class="text-2xl font-bold">
                    {{  $t('projects.projects_label_title') }}
                </h1>
            </div>
            <div class="flex">
                <va-button @click="loadProjects">
                    {{ $t('common.refresh_button_title') }}
                </va-button>
            </div>
            <div class="flex">
                <va-button @click="router.push({ name: 'ProjectCreate' })">
                    {{ $t('projects.new_project_button_title') }}
                </va-button>
            </div>
        </div>

        <div class="flex w-full">
            <hr class="w-full border-t border-gray-300">
        </div>

        <div class="flex flex-row">
            <div v-if="isError" class="flex">
                <h1 class="text-2xl font-bold">
                    {{ $t('projects.projects_error_label_title') }}
                </h1>
            </div>

            <div v-else class="flex flex-row w-full">
                <div 
                    v-if="projects.length == 0" 
                    class="flex flex-row w-full items-center justify-center"
                >
                    Empty projects
                </div>

                <va-list v-else class="flex w-full mx-4 flex-col gap-4">
                    <va-list-item 
                        v-for="project in projects" 
                        :key="project.id"
                        class="flex w-full list__item"
                    >
                        <va-list-item-section avatar>
                            <va-avatar>
                                <va-icon name="music_note" />
                            </va-avatar>
                        </va-list-item-section>

                        <va-list-item-section>
                            <va-list-item-label>
                                <b>{{ project.title }}</b>
                            </va-list-item-label>

                            <va-list-item-label caption>
                                {{ project.description }}
                            </va-list-item-label>
                        </va-list-item-section>
                        
                        <va-list-item-section icon>
                            <div class="flex flex-row gap-2">
                                <va-icon
                                    name="play_circle"
                                    color="primary"
                                    size="large"
                                    class="cursor-pointer"
                                    @click="router.push({ name: 'ProjectView', params: { id: project.id } })"
                                />
                                <va-icon 
                                    name="delete" 
                                    color="danger" 
                                    size="large" 
                                    @click="deleteProject(project.id)"
                                />
                            </div>
                        </va-list-item-section>
                    </va-list-item>
                </va-list>
            </div>
        </div>
    </div>
</template>

<style scoped>
.list__item {
  margin-bottom: 20px;
  border-bottom: 1px solid #e5e7eb;
  padding-bottom: 20px;
}

.list__item:last-child {
  border-bottom: none;
  margin-bottom: 0;
  padding-bottom: 0;
}
</style>