<script setup>
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
//import { useForm } from 'vuestic-ui'
import useProjectService from '@/services/projectService'

const isLoading = ref(false)
const fileInput = ref(null)

const router = useRouter()
//const { isValid, validate } = useForm('formRef')
const projectService = useProjectService()

const file = ref(null)
const uploadForm = reactive({
  title: '',
  description: '',
})

const handleFileChange = (event) => {
  const selectedFile = event.target.files[0]
  if (selectedFile) {
    if (selectedFile.type === 'audio/mpeg' || selectedFile.name.endsWith('.mp3')) {
      file.value = selectedFile
    } else {
      alert('Please select an MP3 file only.')
      event.target.value = ''
      file.value = null
    }
  }
}

const handleSubmit = async () => {
    if (!file.value) {
        console.error('ProjectCreateView::handleSubmit: File is null')
        return
    }
    console.log('ProjectCreateView::handleSubmit: Form. ', uploadForm.title, (file.value != null))

    isLoading.value = true
    try {
        const response = await projectService.createProject(
            uploadForm.title,
            uploadForm.description,
            file.value
        )
        if (response) {
            console.log('UploadProject response: ', response)
            router.push({ name: 'ProjectView', params: { id: response.id } })
        }
        else {
            console.error('ProjectCreateView::handleSubmit: Response is null')
        }
    }
    catch (error) {
        console.error('ProjectCreateView::handleSubmit: Exception: ', error)

        uploadForm.title = ''
        uploadForm.description = ''
        file.value = null
    }
    finally {
        isLoading.value = false
    }
}
</script>

<template>
  <div class="min-h-screen bg-gradient-to-br from-purple-50 via-blue-50 to-indigo-100 py-12 px-4 sm:px-6 lg:px-8">
    <div class="max-w-2xl mx-auto">
      <!-- Header -->
      <div class="text-center mb-8">
        <h1 class="text-4xl font-bold text-gray-900 mb-2">
          {{ $t('project.create_project_title') }}
        </h1>
      </div>

      <!-- Form Card -->
      <div class="bg-white rounded-2xl shadow-xl p-8 border border-gray-100">
        <form ref="formRef" @submit.prevent="handleSubmit" class="space-y-6">
          <!-- Title Field -->
          <div class="space-y-2">
            <label for="title" class="block text-sm font-semibold text-gray-700">
              {{ $t('project.project_title_label') }}
            </label>
            <va-input
              id="title"
              v-model="uploadForm.title"
              placeholder="Enter your project title..."
              class="w-full"
              :rules="[value => !!value || 'Title is required']"
              variant="outlined"
              color="primary"
            >
              <template #prepend>
                <va-icon name="music_note" class="text-purple-500" />
              </template>
            </va-input>
          </div>

          <!-- Description Field -->
          <div class="space-y-2">
            <label for="description" class="block text-sm font-semibold text-gray-700">
              {{ $t('project.project_description_label') }}
            </label>
            <va-textarea
              id="description"
              v-model="uploadForm.description"
              placeholder="Describe your project..."
              class="w-full"
              variant="outlined"
              color="primary"
              rows="4"
              autosize
            >
              <template #prepend>
                <va-icon name="description" class="text-blue-500" />
              </template>
            </va-textarea>
          </div>

          <!-- File Upload Area -->
          <div class="space-y-2">
            <label class="block text-sm font-semibold text-gray-700">
              Audio File (MP3 only)
            </label>
            <div
              class="relative border-2 border-dashed border-gray-300 rounded-xl p-8 text-center hover:border-purple-400 transition-colors duration-200"
              :class="{ 'border-purple-500 bg-purple-50': file }"
            >
              <input
                ref="fileInput"
                type="file"
                accept=".mp3,audio/mpeg"
                @change="handleFileChange"
                class="absolute inset-0 w-full h-full opacity-0 cursor-pointer"
              />
              
              <div class="space-y-4">
                <div class="flex justify-center">
                  <div class="w-16 h-16 bg-gradient-to-br from-purple-500 to-blue-600 rounded-full flex items-center justify-center">
                    <va-icon 
                      name="cloud_upload" 
                      class="text-white text-2xl"
                    />
                  </div>
                </div>
                
                <div v-if="!file" class="space-y-2">
                  <p class="text-lg font-medium text-gray-700">
                    Drop your MP3 file here
                  </p>
                  <p class="text-sm text-gray-500">
                    or click to browse files
                  </p>
                </div>
                
                <div v-else class="space-y-2">
                  <div class="flex items-center justify-center space-x-2">
                    <va-icon name="check_circle" class="text-green-500 text-xl" />
                    <p class="text-lg font-medium text-gray-700">
                      File selected successfully!
                    </p>
                  </div>
                  <p class="text-sm text-gray-600">
                    {{ file.name }}
                  </p>
                  <p class="text-xs text-gray-500">
                    {{ (file.size / 1024 / 1024).toFixed(2) }} MB
                  </p>
                </div>
              </div>
            </div>
            
            <p class="text-xs text-gray-500 text-center">
              Only MP3 files are allowed. Maximum file size: 50MB
            </p>
          </div>

          <!-- Submit Button -->
          <div class="pt-6">
            <va-button
              type="submit"
              :loading="isLoading"
              :disabled="!file || !uploadForm.title"
              class="w-full h-12 text-lg font-semibold"
              color="primary"
              gradient
            >
              <template #prepend>
                <va-icon name="add" />
              </template>
              {{ isLoading ? 'Creating Project...' : 'Create Project' }}
            </va-button>
          </div>
        </form>
      </div>

      <!-- Back Link -->
      <div class="text-center mt-6">
        <va-button
          variant="text"
          color="secondary"
          @click="router.back()"
          class="text-gray-600 hover:text-gray-800"
        >
          <template #prepend>
            <va-icon name="arrow_back" />
          </template>
          Back to Projects
        </va-button>
      </div>
    </div>
  </div>
</template>

<style scoped>
/* Custom styles for better visual appeal */
.va-input, .va-textarea {
  @apply transition-all duration-200;
}

.va-input:focus-within, .va-textarea:focus-within {
  @apply transform scale-[1.02];
}

/* Gradient animation for the upload area */
.border-dashed {
  background-image: linear-gradient(45deg, transparent 40%, rgba(147, 51, 234, 0.1) 50%, transparent 60%);
  background-size: 200% 200%;
  animation: shimmer 2s ease-in-out infinite;
}

@keyframes shimmer {
  0% { background-position: -200% 0; }
  100% { background-position: 200% 0; }
}
</style>