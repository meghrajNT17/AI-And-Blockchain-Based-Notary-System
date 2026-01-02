const API_CONFIG = {
  BASE_URL: process.env.REACT_APP_API_URL || 'https://localhost:7001/api',
  ENDPOINTS: {
    DOCUMENT_VERIFY: '/document/verify',
    CHATBOT: '/chatbot',
    BLOCKCHAIN_NOTARIZE: '/blockchain/notarize',
    BLOCKCHAIN_VERIFY: '/blockchain/verify',
    BLOCKCHAIN_DETAILS: '/blockchain/details'
  }
};

export default API_CONFIG;