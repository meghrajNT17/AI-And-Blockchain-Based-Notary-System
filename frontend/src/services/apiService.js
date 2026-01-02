import axios from 'axios';
import API_CONFIG from '../config/apiConfig';

const apiClient = axios.create({
  baseURL: API_CONFIG.BASE_URL,
  timeout: 30000,
  headers: { 'Content-Type': 'application/json' },
});

export const verifyDocument = async (file) => {
  const formData = new FormData();
  formData.append('file', file);

  const response = await apiClient.post(API_CONFIG.ENDPOINTS.DOCUMENT_VERIFY, formData, {
    headers: { 'Content-Type': 'multipart/form-data' },
  });
  return response.data;
};

export const sendChatbotMessage = async (message) => {
  const response = await apiClient.post(API_CONFIG.ENDPOINTS.CHATBOT, { message });
  return response.data;
};

export default { verifyDocument, sendChatbotMessage };