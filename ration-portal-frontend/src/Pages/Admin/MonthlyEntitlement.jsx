import { useEffect, useState } from 'react';
import { adminAPI } from '../../api';
import { toast } from 'react-toastify';
import DataTable from '../../components/DataTable';

const MonthlyEntitlement = () => {
    const [entitlements, setEntitlements] = useState([]);
    const [showForm, setShowForm] = useState(false);
    const [editMode, setEditMode] = useState(false);
    const [loading, setLoading] = useState(true);
    const [formData, setFormData] = useState({
        grainType: 'Rice',
        quantityPerPerson: '',
        month: new Date().getMonth() + 1,
        year: new Date().getFullYear(),
    });
    const [editId, setEditId] = useState(null);

    const grainTypes = ['Rice', 'Wheat', 'Sugar', 'Oil'];
    const months = [
        'January', 'February', 'March', 'April', 'May', 'June',
        'July', 'August', 'September', 'October', 'November', 'December'
    ];

    useEffect(() => {
        fetchEntitlements();
    }, []);

    const fetchEntitlements = async () => {
        try {
            const data = await adminAPI.getAllEntitlements();
            setEntitlements(data || []);
        } catch (error) {
            console.error('Error fetching entitlements:', error);
            toast.error('Failed to load entitlements');
        } finally {
            setLoading(false);
        }
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        try {
            if (editMode) {
                await adminAPI.updateEntitlement(editId, {
                    ...formData,
                    quantityPerPerson: parseFloat(formData.quantityPerPerson),
                });
                toast.success('Entitlement updated successfully');
            } else {
                await adminAPI.createEntitlement({
                    ...formData,
                    quantityPerPerson: parseFloat(formData.quantityPerPerson),
                });
                toast.success('Entitlement created successfully');
            }
            setShowForm(false);
            setEditMode(false);
            setEditId(null);
            setFormData({
                grainType: 'Rice',
                quantityPerPerson: '',
                month: new Date().getMonth() + 1,
                year: new Date().getFullYear(),
            });
            fetchEntitlements();
        } catch (error) {
            console.error('Error saving entitlement:', error);
            toast.error(error.response?.data?.message || 'Failed to save entitlement');
        }
    };

    const handleEdit = (entitlement) => {
        setFormData({
            grainType: entitlement.grainType,
            quantityPerPerson: entitlement.quantityPerPerson,
            month: entitlement.month,
            year: entitlement.year,
        });
        setEditId(entitlement.entitlementId);
        setEditMode(true);
        setShowForm(true);
    };

    const columns = [
        { key: 'entitlementId', label: 'ID' },
        { key: 'grainType', label: 'Grain Type' },
        {
            key: 'quantityPerPerson',
            label: 'Quantity per Person (kg)',
            render: (row) => `${row.quantityPerPerson} kg`,
        },
        {
            key: 'month',
            label: 'Month',
            render: (row) => months[row.month - 1],
        },
        { key: 'year', label: 'Year' },
        {
            key: 'actions',
            label: 'Actions',
            render: (row) => (
                <button
                    onClick={() => handleEdit(row)}
                    className="bg-blue-600 text-white px-3 py-1 rounded text-sm hover:bg-blue-700 transition"
                >
                    Edit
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
                    <h3 className="text-lg font-semibold text-gray-700">Monthly Entitlement</h3>
                    <p className="text-sm text-gray-500 mt-1">Manage monthly grain entitlement per person</p>
                </div>
                <button
                    onClick={() => {
                        setShowForm(!showForm);
                        setEditMode(false);
                        setEditId(null);
                        setFormData({
                            grainType: 'Rice',
                            quantityPerPerson: '',
                            month: new Date().getMonth() + 1,
                            year: new Date().getFullYear(),
                        });
                    }}
                    className="bg-blue-600 text-white px-6 py-2 rounded-lg hover:bg-blue-700 transition"
                >
                    {showForm ? 'Cancel' : '+ Create Entitlement'}
                </button>
            </div>

            {showForm && (
                <div className="bg-white rounded-lg shadow-md p-6 mb-6">
                    <h4 className="text-lg font-semibold text-gray-800 mb-4">
                        {editMode ? 'Update Entitlement' : 'Create New Entitlement'}
                    </h4>
                    <form onSubmit={handleSubmit} className="grid grid-cols-1 md:grid-cols-2 gap-4">
                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-1">
                                Grain Type
                            </label>
                            <select
                                required
                                value={formData.grainType}
                                onChange={(e) => setFormData({ ...formData, grainType: e.target.value })}
                                className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:outline-none"
                            >
                                {grainTypes.map((type) => (
                                    <option key={type} value={type}>
                                        {type}
                                    </option>
                                ))}
                            </select>
                        </div>

                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-1">
                                Quantity per Person (kg)
                            </label>
                            <input
                                type="number"
                                required
                                min="0.1"
                                step="0.1"
                                value={formData.quantityPerPerson}
                                onChange={(e) => setFormData({ ...formData, quantityPerPerson: e.target.value })}
                                className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:outline-none"
                                placeholder="e.g., 5"
                            />
                        </div>

                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-1">
                                Month
                            </label>
                            <select
                                required
                                value={formData.month}
                                onChange={(e) => setFormData({ ...formData, month: parseInt(e.target.value) })}
                                className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:outline-none"
                            >
                                {months.map((month, index) => (
                                    <option key={index} value={index + 1}>
                                        {month}
                                    </option>
                                ))}
                            </select>
                        </div>

                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-1">
                                Year
                            </label>
                            <input
                                type="number"
                                required
                                min="2020"
                                max="2050"
                                value={formData.year}
                                onChange={(e) => setFormData({ ...formData, year: parseInt(e.target.value) })}
                                className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:outline-none"
                            />
                        </div>

                        <div className="md:col-span-2">
                            <button
                                type="submit"
                                className="bg-green-600 text-white px-6 py-2 rounded-lg hover:bg-green-700 transition"
                            >
                                {editMode ? 'Update Entitlement' : 'Create Entitlement'}
                            </button>
                        </div>
                    </form>
                </div>
            )}

            <DataTable columns={columns} data={entitlements} />
        </div>
    );
};

export default MonthlyEntitlement;
