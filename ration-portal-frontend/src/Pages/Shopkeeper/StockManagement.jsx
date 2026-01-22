import { useEffect, useState } from 'react';
import { shopkeeperAPI } from '../../api';
import { toast } from 'react-toastify';
import DataTable from '../../components/DataTable';

const StockManagement = () => {
    const [allocations, setAllocations] = useState([]);
    const [currentStock, setCurrentStock] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        fetchData();
    }, []);

    const fetchData = async () => {
        try {
            const [allocs, stock] = await Promise.all([
                shopkeeperAPI.getMyAllocations(),
                shopkeeperAPI.viewCurrentStock(),
            ]);
            setAllocations(allocs || []);
            setCurrentStock(stock || []);
        } catch (error) {
            console.error('Error fetching stock data:', error);
            toast.error('Failed to load stock data');
        } finally {
            setLoading(false);
        }
    };

    const handleConfirmStock = async () => {
        const pendingCount = allocations.filter(a => a.status === 'Pending').length;
        if (pendingCount === 0) {
            toast.info('No pending allocations to confirm');
            return;
        }

        if (!confirm(`Confirm all ${pendingCount} pending allocations?`)) return;

        try {
            await shopkeeperAPI.confirmAllPendingStock();
            toast.success('Stock confirmed successfully');
            fetchData();
        } catch (error) {
            console.error('Error confirming stock:', error);
            toast.error(error.response?.data?.message || 'Failed to confirm stock');
        }
    };

    const allocationColumns = [
        { key: 'allocationId', label: 'ID' },
        { key: 'grainType', label: 'Grain Type' },
        {
            key: 'quantity',
            label: 'Quantity (kg)',
            render: (row) => `${row.quantity} kg`,
        },
        {
            key: 'allocationDate',
            label: 'Allocated On',
            render: (row) => new Date(row.allocationDate).toLocaleDateString(),
        },
        {
            key: 'status',
            label: 'Status',
            render: (row) => (
                <span
                    className={`px-3 py-1 rounded-full text-xs font-medium ${row.status === 'Confirmed'
                            ? 'bg-green-100 text-green-800'
                            : 'bg-yellow-100 text-yellow-800'
                        }`}
                >
                    {row.status}
                </span>
            ),
        },
    ];

    const pendingAllocations = allocations.filter(a => a.status === 'Pending');

    if (loading) {
        return <div className="text-center text-gray-600">Loading...</div>;
    }

    return (
        <div>
            {/* Current Stock */}
            <div className="bg-white rounded-lg shadow-md p-6 mb-6">
                <h3 className="text-lg font-semibold text-gray-800 mb-4">Current Stock</h3>
                {currentStock.length === 0 ? (
                    <p className="text-gray-500 text-center py-4">No stock available</p>
                ) : (
                    <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
                        {currentStock.map((item, index) => (
                            <div key={index} className="border border-gray-200 rounded-lg p-4 text-center bg-gray-50">
                                <p className="text-sm text-gray-600 mb-1">{item.grainType}</p>
                                <p className="text-3xl font-bold text-gray-900">{item.quantity}</p>
                                <p className="text-xs text-gray-500 mt-1">kg</p>
                            </div>
                        ))}
                    </div>
                )}
            </div>

            {/* Pending Allocations */}
            {pendingAllocations.length > 0 && (
                <div className="bg-yellow-50 border border-yellow-200 rounded-lg p-4 mb-6">
                    <div className="flex items-center justify-between">
                        <div>
                            <h4 className="font-semibold text-yellow-800">Pending Allocations</h4>
                            <p className="text-sm text-yellow-700 mt-1">
                                You have {pendingAllocations.length} pending stock allocations. Confirm to add them to your current stock.
                            </p>
                        </div>
                        <button
                            onClick={handleConfirmStock}
                            className="bg-green-600 text-white px-6 py-2 rounded-lg hover:bg-green-700 transition"
                        >
                            Confirm All
                        </button>
                    </div>
                </div>
            )}

            {/* Allocations Table */}
            <div className="mb-6">
                <h3 className="text-lg font-semibold text-gray-700 mb-4">Stock Allocation History</h3>
                <DataTable columns={allocationColumns} data={allocations} />
            </div>
        </div>
    );
};

export default StockManagement;
