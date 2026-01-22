import { useEffect, useState } from 'react';
import { adminAPI } from '../../api';
import { toast } from 'react-toastify';
import DataTable from '../../components/DataTable';

const ManageShops = () => {
    const [shops, setShops] = useState([]);
    const [shopkeepers, setShopkeepers] = useState([]);
    const [showForm, setShowForm] = useState(false);
    const [loading, setLoading] = useState(true);
    const [formData, setFormData] = useState({
        shopName: '',
        location: '',
        shopkeeperId: '',
    });

    useEffect(() => {
        fetchData();
    }, []);

    const fetchData = async () => {
        try {
            const [shopsData, shopkeepersData] = await Promise.all([
                adminAPI.getAllShops(),
                adminAPI.getAllShopkeepers(),
            ]);
            setShops(shopsData || []);
            // Filter only approved shopkeepers
            setShopkeepers((shopkeepersData || []).filter(sk => sk.status === 'Active'));
        } catch (error) {
            console.error('Error fetching data:', error);
            toast.error('Failed to load shops data');
        } finally {
            setLoading(false);
        }
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        try {
            await adminAPI.createShop(formData);
            toast.success('Shop created successfully');
            setShowForm(false);
            setFormData({ shopName: '', location: '', shopkeeperId: '' });
            fetchData();
        } catch (error) {
            console.error('Error creating shop:', error);
            toast.error(error.response?.data?.message || 'Failed to create shop');
        }
    };

    const handleSuspend = async (shopkeeperId) => {
        if (!confirm('Are you sure you want to suspend this shopkeeper?')) return;

        try {
            await adminAPI.suspendShopkeeper(shopkeeperId);
            toast.success('Shopkeeper suspended successfully');
            fetchData();
        } catch (error) {
            console.error('Error suspending shopkeeper:', error);
            toast.error(error.response?.data?.message || 'Failed to suspend shopkeeper');
        }
    };

    const columns = [
        { key: 'shopId', label: 'Shop ID' },
        { key: 'shopName', label: 'Shop Name' },
        { key: 'location', label: 'Location' },
        {
            key: 'shopkeeper',
            label: 'Shopkeeper',
            render: (row) => row.shopkeeper?.name || 'N/A',
        },
        {
            key: 'status',
            label: 'Status',
            render: (row) => (
                <span
                    className={`px-3 py-1 rounded-full text-xs font-medium ${row.status === 'Active' ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'
                        }`}
                >
                    {row.status}
                </span>
            ),
        },
        {
            key: 'actions',
            label: 'Actions',
            render: (row) => (
                <button
                    onClick={() => handleSuspend(row.shopkeeperId)}
                    className="bg-red-600 text-white px-3 py-1 rounded text-sm hover:bg-red-700 transition"
                    disabled={row.shopkeeper?.status === 'Suspended'}
                >
                    Suspend
                </button>
            ),
        },
    ];

    if (loading) {
        return <div className="text-center text-gray-600">Loading...</div>;
    }

    return (
        <div>
            <div className="mb-6 flex items-center justify-between">
                <div>
                    <h3 className="text-lg font-semibold text-gray-700">Manage Shops</h3>
                    <p className="text-sm text-gray-500 mt-1">Create and manage ration shops</p>
                </div>
                <button
                    onClick={() => setShowForm(!showForm)}
                    className="bg-blue-600 text-white px-6 py-2 rounded-lg hover:bg-blue-700 transition"
                >
                    {showForm ? 'Cancel' : '+ Add New Shop'}
                </button>
            </div>

            {showForm && (
                <div className="bg-white rounded-lg shadow-md p-6 mb-6">
                    <h4 className="text-lg font-semibold text-gray-800 mb-4">Create New Shop</h4>
                    <form onSubmit={handleSubmit} className="space-y-4">
                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-1">
                                Shop Name
                            </label>
                            <input
                                type="text"
                                required
                                value={formData.shopName}
                                onChange={(e) => setFormData({ ...formData, shopName: e.target.value })}
                                className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:outline-none"
                                placeholder="Enter shop name"
                            />
                        </div>

                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-1">
                                Location
                            </label>
                            <input
                                type="text"
                                required
                                value={formData.location}
                                onChange={(e) => setFormData({ ...formData, location: e.target.value })}
                                className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:outline-none"
                                placeholder="Enter shop location"
                            />
                        </div>

                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-1">
                                Select Shopkeeper
                            </label>
                            <select
                                required
                                value={formData.shopkeeperId}
                                onChange={(e) => setFormData({ ...formData, shopkeeperId: e.target.value })}
                                className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:outline-none"
                            >
                                <option value="">-- Select Shopkeeper --</option>
                                {shopkeepers.map((sk) => (
                                    <option key={sk.userId} value={sk.userId}>
                                        {sk.name} ({sk.email})
                                    </option>
                                ))}
                            </select>
                        </div>

                        <button
                            type="submit"
                            className="bg-green-600 text-white px-6 py-2 rounded-lg hover:bg-green-700 transition"
                        >
                            Create Shop
                        </button>
                    </form>
                </div>
            )}

            <DataTable columns={columns} data={shops} searchable searchPlaceholder="Search shops..." />
        </div>
    );
};

export default ManageShops;
