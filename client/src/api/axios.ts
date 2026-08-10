import { api } from './axiosInstance'

export async function detectObjects(blob: Blob): Promise<any> {
    const formData = new FormData();
    formData.append('image', blob, 'frame.jpg');

    const { data } = await api.post('/detect', formData)
    return data
}