import { useState, useEffect } from 'react';
import { shopkeeperAPI, adminAPI } from '../../api';
import { toast } from 'react-toastify';

const DistributeRation = () => {
    const [cardNumber, setCardNumber] = useState('');
    const [citizenData, setCitizenData] = useState(null);
    const [entitlements, setEntitlements] = useState([]);
    const [grainType, setGrainType] = useState('');
    const [loading, setLoading] = useState(false);

    useEffect(() => {
        fetchEntitlements();
    }, []);

    const fetchEntitlements = async () => {
        try {
            const data = await adminAPI.getAllEntitlements();
            // Get current month's entitlements
            const currentMonth = new Date().getMonth() + 1;
            const currentYear = new Date().getFullYear();
            const filtered = (data || []).filter(
                e => e.month === currentMonth && e.year === currentYear
            );
            setEntitlements(filtered);
        } catch (error) {
            console.error('Error fetching entitlements:', error);
        }
    };

    const handleSearch = async () => {
        if (!cardNumber || cardNumber.length !== 12) {
            toast.error('Please enter a valid 12-digit card number');
            return;
        }

        setLoading(true);
        try {
            const citizens = await shopkeeperAPI.getCitizensUnderShop();
            const citizen = citizens.find(c => c.cardNumber === cardNumber);

            if (!citizen) {
                toast.error('Citizen not found under your shop');
                setCitizenData(null);
            } else {
                setCitizenData(citizen);
                setGrainType('');
            }
        } catch (error) {
            console.error('Error searching citizen:', error);
            toast.error('Failed to search citizen');
        } finally {
            setLoading(false);
        }
    };

    const handleDistribute = async () => {
        if (!grainType) {
            toast.error('Please select a grain type');
            return;
        }

        const entitlement = entitlements.find(e => e.grainType === grainType);
        if (!entitlement) {
            toast.error('No entitlement found for this grain type');
            return;
        }

        const quantity = citizenData.familyMemberCount * entitlement.quantityPerPerson;

        if (!confirm(`Distribute ${quantity} kg of ${grainType} to ${citizenData.headOfFamilyName}?`)) {
            return;
        }

        try {
            await shopkeeperAPI.distributeRation({
                cardNumber: cardNumber,
                grainType: grainType,
                quantity: quantity,
            });
            toast.success('Ration distributed successfully!');
            setCitizenData(null);
            setCardNumber('');
            setGrainType('');
        } catch (error) {
            console.error('Error distributing ration:', error);
            toast.error(error.response?.data?.message || 'Failed to distribute ration');
        }
    };

    const selectedEntitlement = grainType ? entitlements.find(e => e.grainType === grainType) : null;
    const calculatedQuantity = citizenData && selectedEntitlement
        ? citizenData.familyMemberCount * selectedEntitlement.quantityPerPerson
        : 0;

    return (
        <div>
            <div className="mb-6">
                <h3 className="text-lg font-semibold text-gray-700">Distribute Ration</h3>
                <p className="text-sm text-gray-500 mt-1">Search citizen and distribute ration</p>
            </div>

            {/* Search Citizen */}
            <div className="bg-white rounded-lg shadow-md p-6 mb-6">
                <h4 className="text-lg font-semibold text-gray-800 mb-4">Search Citizen</h4>
                <div className="flex gap-4">
                    <input
                        type="text"
                        maxLength={12}
                        value={cardNumber}
                        onChange={(e) => setCardNumber(e.target.value)}
                        className="flex-1 px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:outline-none"
                        placeholder="Enter 12-digit card number"
                    />
                    <button
                        onClick={handleSearch}
                        disabled={loading}
                        className="bg-blue-600 text-white px-6 py-2 rounded-lg hover:bg-blue-700 transition disabled:opacity-50"
                    >
                        {loading ? 'Searching...' : 'Search'}
                    </button>
                </div>
            </div>

            {/* Citizen Details */}
            {citizenData && (
                <div className="bg-white rounded-lg shadow-md p-6 mb-6">
                    <h4 className="text-lg font-semibold text-gray-800 mb-4">Citizen Details</h4>
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mb-6">
                        <div>
                            <p className="text-sm text-gray-600">Card Number</p>
                            <p className="text-lg font-medium text-gray-900">{citizenData.cardNumber}</p>
                        </div>
                        <div>
                            <p className="text-sm text-gray-600">Head of Family</p>
                            <p className="text-lg font-medium text-gray-900">{citizenData.headOfFamilyName}</p>
                        </div>
                        <div>
                            <p className="text-sm text-gray-600">Family Members</p>
                            <p className="text-lg font-medium text-gray-900">{citizenData.familyMemberCount}</p>
                        </div>
                        <div>
                            <p className="text-sm text-gray-600">Status</p>
                            <span className="inline-block px-3 py-1 rounded-full text-sm font-medium bg-green-100 text-green-800">
                                {citizenData.status}
                            </span>
                        </div>
                        <div className="md:col-span-2">
                            <p className="text-sm text-gray-600">Address</p>
                            <p className="text-lg font-medium text-gray-900">{citizenData.address}</p>
                        </div>
                    </div>

                    <div className="border-t pt-6">
                        <h5 className="font-semibold text-gray-800 mb-4">Distribute Ration</h5>
                        <div className="space-y-4">
                            <div>
                                <label className="block text-sm font-medium text-gray-700 mb-1">
                                    Select Grain Type
                                </label>
                                <select
                                    value={grainType}
                                    onChange={(e) => setGrainType(e.target.value)}
                                    className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:outline-none"
                                >
                                    <option value="">-- Select Grain --</option>
                                    {entitlements.map((e) => (
                                        <option key={e.entitlementId} value={e.grainType}>
                                            {e.grainType} ({e.quantityPerPerson} kg per person)
                                        </option>
                                    ))}
                                </select>
                            </div>

                            {grainType && (
                                <div className="bg-blue-50 border border-blue-200 rounded-lg p-4">
                                    <p className="text-sm text-gray-600">Calculated Quantity</p>
                                    <p className="text-2xl font-bold text-blue-700">
                                        {calculatedQuantity} kg
                                    </p>
                                    <p className="text-xs text-gray-600 mt-1">
                                        {citizenData.familyMemberCount} members × {selectedEntitlement.quantityPerPerson} kg/person
                                    </p>
                                </div>
                            )}

                            <button
                                onClick={handleDistribute}
                                disabled={!grainType}
                                className="w-full bg-green-600 text-white px-6 py-3 rounded-lg hover:bg-green-700 transition disabled:opacity-50 disabled:cursor-not-allowed"
                            >
                                Distribute Ration
                            </button>
                        </div>
                    </div>
                </div>
            )}

            {!citizenData && !loading && cardNumber && (
                <div className="bg-gray-50 rounded-lg p-8 text-center">
                    <p className="text-gray-500">Search for a citizen to begin distribution</p>
                </div>
            )}
        </div>
    );
};

export default DistributeRation;
