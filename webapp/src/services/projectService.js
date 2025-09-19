import api from './apiService';

export default function useProjectService() {
    const CREATE_PROJECT_ACTION = "Project/CreateProject"
    const GET_USER_PROJECTS_ACTION = "Project/GetProjects"
    const DELETE_USER_PROJECT_ACTION = "Project/DeleteProject"
    const GET_PROJECT_BY_ID_ACTION = "Project/GetProjectById"
    const GET_PROJECT_SOURCE_AUDIO_ACTION = "Project/GetProjectSourceAudio"

    const createProject = async (title, description, file) => {
        console.log(`ProjectService::createProject: Start upload new project. Title=${title}, HasFile=${(file != null)}`)

        if (file == null) {
            console.log('createProject: file is null')
            return
        }

        try {
            const formData = new FormData()
            formData.append('title', title)
            formData.append('description', description)
            formData.append('file', file)

            console.log("ProjectService::createProject: post data to server")
            const response = await api.post(CREATE_PROJECT_ACTION, formData, {
                headers: {
                    'Content-Type': 'multipart/form-data'
                }
            })
            
            return response.data
        }
        catch (error) {
            console.error('ProjectService::createProject: Exception: ', error)
            throw error
        }
    }

    const getUserProjects = async () => {
        console.log('ProjectService::getUserProjects: Start get user projects')

        try {
            const response = await api.get(GET_USER_PROJECTS_ACTION)
            return response.data
        }
        catch (error) {
            console.error('ProjectService::getUserProjects: Exception: ', error)
            throw error
        }
    }

    const deleteUserProject = async (projectId) => {
        console.log('ProjectService::deleteUserProject: delete user project. Id=', projectId)

        try {
            const params = {
                projectId: projectId
            }

            const response = await api.delete(DELETE_USER_PROJECT_ACTION, { params: params })
            if (response.status === 200) {
                console.log('ProjectService::deleteUserProject: Successfully deleted project')
                return response.data
            } else {
                console.error('ProjectService::deleteUserProject: Error deleting project. Status:', response.status)
                throw new Error('ProjectService::deleteUserProject: Error deleting project. Status:', response.status)
            }
        }
        catch (error) {
            console.error('ProjectService::deleteUserProject: exception: ', error)
            throw error
        }
    }

    const getProjectById = async (projectId) => {
        console.log('ProjectService::getProjectById: get project by id. Id=', projectId)

        try {
            const params = {    
                projectId: projectId
            }

            const response = await api.get(GET_PROJECT_BY_ID_ACTION, { params: params })
            if (response.status === 200) {
                console.log('ProjectService::getProjectById: Successfully got project')
                return response.data
            } else {
                console.error('ProjectService::getProjectById: Error getting project. Status:', response.status)
                throw new Error('ProjectService::getProjectById: Error getting project. Status:', response.status)
            }
        }
        catch (error) {
            console.error('ProjectService::getProjectById: exception: ', error)
            throw error
        }
    }

    const getProjectSourceAudio = async (projectId) => {
        console.log('ProjectService::getProjectSourceAudio: get project source audio. Id=', 
            projectId)

        try {
            const params = {    
                projectId: projectId
            }

            const response = await api.get(GET_PROJECT_SOURCE_AUDIO_ACTION, { params: params })
            if (response.status === 200) {
                console.log('ProjectService::getProjectSourceAudio: Successfully got project source audio')
                return response.data
            } else {
                console.error('ProjectService::getProjectSourceAudio: Error getting project source audio. Status:', response.status)
                throw new Error('ProjectService::getProjectSourceAudio: Error getting project source audio. Status:', response.status)
            }
        }
        catch (error) {
            console.error('ProjectService::getProjectSourceAudio: exception: ', error)
            throw error
        }
    }

    return {
        getUserProjects,
        deleteUserProject,
        createProject,
        getProjectById,
        getProjectSourceAudio
    }
}