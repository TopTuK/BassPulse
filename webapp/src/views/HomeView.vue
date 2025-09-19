<script setup>
import { useUserStore } from '@/stores/userStore';
const { isAuthenticated } = useUserStore();
</script>

<template>
    <div class="flex flex-col">
        <va-image fit="cover" class="max-h-64 col-span-1 bg-gray-300" src="./images/hero-bg.jpg" />

        <div class="container mx-auto px-5 overflow-x-hidden">
            <section class="grid grid-cols-none lg:grid-cols-2 pb-16 pt-8 items-center">
                <div class="lg:w-5/6 order-2 lg:order-none">
                    <h1 class="text-4xl xl:text-5xl font-bold font-theme-heading text-center lg:text-left">
                        {{ $t('home.app_title') }}
                    </h1>

                    <p class="lg:text-xl mt-10 font-theme-content text-theme-grayish-blue text-center lg:text-left">
                        {{ $t('home.app_description') }}
                    </p>

                    <div v-if="!isAuthenticated" class="flex gap-3 justify-center lg:justify-start mt-10">
                        <va-button preset="primary" class="mr-6 mb-2" size="large">
                            {{ $t('common.signin_button_title') }}
                        </va-button>
                    </div>
                </div>

                <div class="relative order-1 lg:order-none mb-20 lg:mt-0 lg:mb-0 lg:-mr-10">
                    <img class="z-10 w-full" src="/images/spectral_sample.jpg" />
                    <div class="-z-10 bg-theme-primary h-52 w-full sm:h-80 sm:w-full rounded-l-full absolute -right-28 md:-right-48 -bottom-8" />
                </div>
            </section>
        </div>
    </div>
</template>