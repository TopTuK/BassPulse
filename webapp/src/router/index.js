import { createRouter, createWebHistory/*, createWebHashHistory*/ } from 'vue-router';
import { useUserStore } from '@/stores/userStore';

const Home = () => import('@/views/HomeView.vue')
const Login = () => import('@/views/LoginView.vue')
const Profile = () => import("@/views/ProfileView.vue")
const ProjectBase = () => import("@/views/project/ProjectBaseView.vue")
const ProjectList = () => import("@/views/project/ProjectListView.vue")
const ProjectCreate = () => import("@/views/project/ProjectCreateView.vue")
const ProjectView = () => import("@/views/project/ProjectView.vue")

const routes = [
    {
        path: "/:catchAll(.*)",
        redirect: { name: "Home" },
    },
    {
        path: "/",
        name: "Home",
        component: Home,
        meta: {
            title: "home_view_title",
        },
    },
    {
        path: "/login",
        name: "Login",
        component: Login,
        meta: {
          title: "login_view_title",
        },
    },
    {
        path: "/profile",
        name: "Profile",
        component: Profile,
        meta: {
            title: "profile_view_title",
        },
    },
    {
        path: "/projects",
        component: ProjectBase,
        children: [
            {
                path: "",
                component: ProjectList,
                name: "ProjectList",
                meta: {
                    title: "project_list_view_title",
                },
            },
            {
                path: "/:id",
                component: ProjectView,
                name: "ProjectView",
                meta: {
                    title: "project_view_title",
                },
            },
            {
                path: "/create",
                component: ProjectCreate,
                name: "ProjectCreate",
                meta: {
                    title: "project_create_view_title",
                }
            }
        ],
    },
];

const router = createRouter({
    //history: createWebHashHistory(),
    history: createWebHistory(),
    routes,
    scrollBehavior(to, from, savedPosition) {
        return savedPosition || { top: 0 };
    },
});

router.beforeEach(async (to, from) => {
    console.log(`Router::beforeEach: from: ${from.name} -> to: ${to.name}`);    
    
    const userStore = useUserStore();
    // If user is authenticated and trying to access login page, redirect to home
    if (userStore.isAuthenticated && to.name === 'Login') {
        console.log('Router::beforeEach: User is already authenticated, redirecting to home');
        return { name: 'Home' };
    }

    return true;
});

export default router;