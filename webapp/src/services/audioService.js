import api from './apiService';

export default function useAudioService() {
    const EXTRACT_BASS_STEM_ACTION = "Audio/ExtractBassStem"
    const GET_BASS_STEM_STATE_ACTION = "Audio/GetBassStem"

    const getBassStem = async (projectId) => {
        console.log('AudioService::getBassStem: get bass stem. ProjectId=', projectId)

        try {
            const params = {
                projectId: projectId
            }

            const response = await api.get(GET_BASS_STEM_STATE_ACTION, { params: params })
            if (response.status === 200) {
                console.log('AudioService::getBassStem: Successfully extracted bass stem')
                return response.data
            }
            else {
                console.error('AudioService::getBassStem: Error get bass stem state. Status:', response.status)
                throw new Error('AudioService::getBassStem: Error get bass stem state. Status:', response.status)
            }
        }
        catch (error) {
            console.error('AudioService::extractBassStem: exception: ', error)
            throw error
        }
    }

    const extractBassStem = async (projectId) => {
        console.log('AudioService::extractBassStem: extract bass stem. ProjectId=', projectId)

        try {
            const params = {
                projectId: projectId
            }

            const response = await api.get(EXTRACT_BASS_STEM_ACTION, { params: params })
            if (response.status === 200) {
                console.log('AudioService::extractBassStem: Successfully extracted bass stem')
                return response.data // taskId
            } else {
                console.error('AudioService::extractBassStem: Error extracting bass stem. Status:', response.status)
                throw new Error('AudioService::extractBassStem: Error extracting bass stem. Status:', response.status)
            }
        }
        catch (error) {
            console.error('AudioService::extractBassStem: exception: ', error)
            throw error
        }
    }

    return {
        getBassStem,
        extractBassStem
    }
}