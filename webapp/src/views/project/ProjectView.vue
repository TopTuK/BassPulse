<script setup>
import { ref, reactive } from 'vue'
import { useRoute } from 'vue-router';
import SourceAudio from '@/components/project/SourceAudio.vue'
import BassStem from '@/components/project/BassStem.vue'

const route = useRoute();
const projectId = route.params.id;

const step = ref(0)
const steps = reactive([
    { label: 'Source audio' },
    { label: 'Bass stem audio', disabled: true },
    { label: 'Bass stabs', disabled: true },
])

const hasStemChanged = (changeStep = false) => {
    steps[1].disabled = false

    if (changeStep) {
        step.value = 1   
    }
}

const hasTabChanged = (changeStep = false) => {
    steps[2].disabled = false

    if (changeStep) {
        step.value = 2  
    }
}
</script>

<template>
    <div class="flex flex-col m-4">
        <div class="flex flex-row">
            Project view
        </div>

        <div class="flex flex-row">
            <va-stepper 
                v-model="step"
                :steps="steps"
                :controls-hidden="true"
                class="flex flex-1"
            >
                <template #step-content-0>
                    <SourceAudio
                        :projectId="Number(projectId)"
                        @hasStemChanged="hasStemChanged"
                        @hasTabChanged="hasTabChanged"
                    />
                </template>

                <template #step-content-1>
                    <BassStem 
                        :projectId="Number(projectId)"
                    />
                </template>

                <template #step-content-2>
                    <p>Step 3</p>>
                </template>
            </va-stepper>
        </div>
    </div>
</template>