// Environment configuration
const config = {
  apiBaseUrl: 'https://localhost:5188/api',
  environment: import.meta.env.MODE || 'development',
};

export default config;
