import { defineStore } from 'pinia';
import { ref } from 'vue';
import Cookies from 'js-cookie';
import { COOKIE_NAME } from '@/config';

export const useUserStore = defineStore('userStore', () => {
    // Store state
    const isAuthenticated = ref(Boolean(Cookies.get(COOKIE_NAME)));

    return {
        isAuthenticated,
    }
})