import axios from 'axios';
import config from './config';
import { toast } from 'react-toastify';

// Create axios instance with base configuration
const api = axios.create({
    baseURL: config.apiBaseUrl,
    headers: {
        'Content-Type': 'application/json',
    },
});


api.interceptors.request.use(
    (config) => {
        const token = localStorage.getItem('token');
        if (token) {
            config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
    },
    (error) => {
        return Promise.reject(error);
    }
);

// Response interceptor to handle common errors
api.interceptors.response.use(
    (response) => {
        return response.data;
    },
    (error) => {
        // 
        console.error('API Error Details:', {
            url: error.config?.url,
            method: error.config?.method,
            status: error.response?.status,
            statusText: error.response?.statusText,
            data: error.response?.data,
            message: error.message
        });

        if (error.response) {
            // Handle 401 Unauthorized
            if (error.response.status === 401) {
                localStorage.clear();
                window.location.href = '/login';
                toast.error('Session expired. Please login again.');
            }
            // Handle 403 Forbidden
            else if (error.response.status === 403) {
                toast.error('Access denied. Insufficient permissions.');
            }
        } else if (error.request) {
            // Request was made but no response received (CORS, network, backend down)
            console.error('No response received:', error.request);
            toast.error('Cannot connect to server. Please check if backend is running.');
        } else {
            // Something else happened
            console.error('Error:', error.message);
        }
        return Promise.reject(error);
    }
);

// ============= AUTH APIs =============
export const authAPI = {
    register: (data) => api.post('/Auth/register', data),
    login: (data) => api.post('/Auth/login', data),
    logout: () => {
        localStorage.clear();
        window.location.href = '/login';
    },
};

// ============= ADMIN APIs =============
export const adminAPI = {
    // Shopkeeper Management
    getPendingShopkeepers: () => api.get('/Admin/pending-shopkeepers'),
    getAllShopkeepers: () => api.get('/Admin/shopkeepers'),
    approveShopkeeper: (shopkeeperId) => api.put(`/Admin/approve-shopkeeper/${shopkeeperId}`),
    suspendShopkeeper: (shopkeeperId) => api.put(`/Admin/suspend-shopkeeper/${shopkeeperId}`),

    // Shop Management
    createShop: (data) => api.post('/Admin/create-shop', data),
    getAllShops: () => api.get('/Admin/shops'),
    getShopById: (shopId) => api.get(`/Admin/shops/${shopId}`),

    // Stock Allocation
    allocateStock: (data) => api.post('/Admin/allocate-stock', data),
    getAllAllocations: () => api.get('/Admin/allocations'),
    getAllocationsByShop: (shopId) => api.get(`/Admin/allocations/shop/${shopId}`),

    // Monthly Entitlement
    createEntitlement: (data) => api.post('/Admin/create-entitlement', data),
    getAllEntitlements: () => api.get('/Admin/entitlements'),
    updateEntitlement: (entitlementId, data) => api.put(`/Admin/update-entitlement/${entitlementId}`, data),

    // Families & Distribution
    getAllFamilies: () => api.get('/Admin/families'),
    getAllDistributionLogs: () => api.get('/Admin/distribution-logs'),
};

// ============= SHOPKEEPER APIs =============
export const shopkeeperAPI = {
    // Shop Info
    getMyShop: () => api.get('/Shopkeeper/my-shop'),

    // Citizen Management
    getCitizensUnderShop: () => api.get('/Shopkeeper/my-citizens'),
    addCitizen: (data) => api.post('/Shopkeeper/add-citizen', data),

    // Stock Management
    getMyAllocations: () => api.get('/Shopkeeper/my-allocations'),
    confirmAllPendingStock: () => api.post('/Shopkeeper/confirm-stock'),
    viewCurrentStock: () => api.get('/Shopkeeper/current-stock'),

    // Ration Distribution
    distributeRation: (data) => api.post('/Shopkeeper/distribute-ration', data),
    getDistributionHistory: () => api.get('/Shopkeeper/distribution-history'),
};

// ============= CITIZEN APIs =============
export const citizenAPI = {
    getMyRationCard: () => api.get('/Citizen/my-ration-card'),
    getMyEntitlements: () => api.get('/Citizen/my-entitlements'),
    getMyDistributions: () => api.get('/Citizen/my-distributions'),
};

export default api;
