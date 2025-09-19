<script setup>
import { useUserStore } from '@/stores/userStore'

const userStore = useUserStore()
</script>

<template>
    <nav class="flex justify-end flex-col md:flex-row">
        <div v-if="userStore.isAuthenticated">
            <!-- Has Cookie -->
            <ul class="px-10 space-x-10 font-theme-heading font-medium items-center hidden 
                md:flex flex-col space-y-7 md:space-y-0 md:flex-row"
            >
                <li class="uppercase text-white hover:text-theme-secondary transition 
                    duration-200">
                    <router-link :to="{ name: 'ProjectList' }">
                        {{ $t('common.project_button_title') }}
                    </router-link>
                </li>

                <li class="uppercase text-white hover:text-theme-secondary transition 
                    duration-200">
                    <router-link :to="{ name: 'Profile' }">
                        {{ $t('common.profile_button_title') }}
                    </router-link>
                </li>
            </ul>
        </div>

        <div v-else>
            <ul class="space-x-10 font-theme-heading font-medium items-center hidden 
                md:flex flex-col space-y-7 md:space-y-0 md:flex-row"
            >
                <li class="uppercase bg-theme-secondary px-6 py-2 text-white rounded shadow-md 
                    hover:bg-blue-500 border-2 border-transparent hover:border-theme-secondary
                    hover:text-theme-secondary cursor-pointer transition duration-200"
                >
                    <router-link to="Login">
                        {{ $t('common.signin_button_title') }}
                    </router-link>
                </li>
            </ul>
        </div>
    </nav>
</template>