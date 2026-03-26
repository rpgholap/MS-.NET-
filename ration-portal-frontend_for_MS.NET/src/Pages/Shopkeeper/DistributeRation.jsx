import { adminAPI, shopkeeperAPI } from '../../api';
import { toast } from 'react-toastify';
import { getUserId } from '../../utils/authUtils';
import { useEffect, useState } from 'react';

const DistributeRation = () => {
    const [cardNumber, setCardNumber] = useState('');
    const [citizenData, setCitizenData] = useState(null);
    const [entitlements, setEntitlements] = useState([]);
    const [selectedGrains, setSelectedGrains] = useState([]);
    const [loading, setLoading] = useState(false);
    const [citizens, setCitizens] = useState([]);

    const [showOtpModal, setShowOtpModal] = useState(false);
    const [otp, setOtp] = useState('');
    const [otpError, setOtpError] = useState('');
    const [otpLoading, setOtpLoading] = useState(false);

    useEffect(() => {
        fetchEntitlements();
        fetchMyCitizens();
    }, []);

    const fetchEntitlements = async () => {
        try {
            const data = await shopkeeperAPI.getEntitlements();
            setEntitlements(data || []);
        } catch (err) {
            console.error('Error fetching entitlements:', err);
            toast.error('Failed to load entitlements. Please contact admin.');
        }
    };

    const fetchMyCitizens = async () => {
        try {
            const shopkeeperId = getUserId();
            const data = await shopkeeperAPI.getCitizensUnderShop(shopkeeperId);
            setCitizens(data || []);
        } catch (err) {
            console.error(err);
        }
    };

    const performSearch = async (cardNum) => {
        setLoading(true);
        try {
            const localCitizen = citizens.find(c => c.cardNumber === cardNum);
            if (localCitizen) {
                setCitizenData(localCitizen);
                setSelectedGrains([]);
                return;
            }

            const shopkeeperId = getUserId();
            const data = await shopkeeperAPI.getCitizensUnderShop(shopkeeperId);
            const citizen = data.find(c => c.cardNumber === cardNum);

            if (!citizen) {
                toast.error('Citizen not found under your shop');
                setCitizenData(null);
            } else {
                setCitizenData(citizen);
                setSelectedGrains([]);
            }
        } catch {
            toast.error('Search failed');
        } finally {
            setLoading(false);
        }
    };

    const handleSearch = () => {
        if (!cardNumber || cardNumber.length < 10) {
            toast.error('Enter valid ration card number');
            return;
        }
        performSearch(cardNumber);
    };

    const handleCitizenSelect = (e) => {
        const value = e.target.value;
        setCardNumber(value);
        if (!value) {
            setCitizenData(null);
            setSelectedGrains([]);
            return;
        }
        const citizen = citizens.find(c => c.cardNumber === value);
        citizen ? setCitizenData(citizen) : performSearch(value);
    };

    const handleGrainToggle = (grain) => {
        setSelectedGrains(prev =>
            prev.includes(grain)
                ? prev.filter(g => g !== grain)
                : [...prev, grain]
        );
    };

    const handleDistributeClick = async () => {
        if (selectedGrains.length === 0) {
            toast.error('Select at least one grain');
            return;
        }

        if (!citizenData?.citizenEmail) {
            toast.error('Citizen email not found');
            return;
        }

        try {
            setOtpLoading(true);
            const shopkeeperId = getUserId();

            const payload = {
                shopkeeperId: parseInt(shopkeeperId),
                citizenEmail: citizenData.citizenEmail,
                cardNumber: cardNumber
            };

            await shopkeeperAPI.generateOtp(payload);

            toast.success('OTP sent to citizen email');
            setOtp('');
            setOtpError('');
            setShowOtpModal(true);
        } catch (err) {
            console.error('OTP Generation Error:', err);
            toast.error(err.response?.data?.message || 'Failed to generate OTP');
        } finally {
            setOtpLoading(false);
        }
    };

    const verifyOtpAndDistribute = async () => {
        if (otp.length !== 6) {
            setOtpError('Enter valid 6-digit OTP');
            return;
        }

        try {
            const payload = {
                cardNumber,
                grains: selectedGrains,
                otp
            };

            const response = await shopkeeperAPI.distributeRation(payload);

            toast.success('Ration distributed successfully');
            if (response.errors) {
                response.errors.forEach(err => toast.warning(err));
            }

            setShowOtpModal(false);
            setCitizenData(null);
            setCardNumber('');
            setSelectedGrains([]);
            setOtp('');
        } catch (err) {
            setOtpError(err?.response?.data?.message || 'Invalid OTP or distribution failed');
        }
    };

    const getGrainDetails = (grainName) => {
        const ent = entitlements.find(e => (e.grain || e.Grain) === grainName);
        if (!ent || !citizenData) return 0;
        const qty = (ent.quantityPerPerson || ent.QuantityPerPerson) * citizenData.familyMemberCount;
        return qty.toFixed(2);
    };

    return (
        <div className="animate-in fade-in duration-500 max-w-7xl mx-auto">
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-8 pt-4">
                {/* LEFT COLUMN: IDENTIFICATION */}
                <div className="space-y-6 ">
                    <div className="bg-white rounded-2xl shadow-sm border border-gray-100 p-8">
                        <div className="space-y-6">
                            <div>
                                <label className="block text-xs font-bold text-gray-400 uppercase mb-3 tracking-widest">Select Citizen</label>
                                <select
                                    value={cardNumber}
                                    onChange={handleCitizenSelect}
                                    className="w-full px-5 py-3.5 border border-gray-100 rounded-xl focus:ring-2 focus:ring-[#003D82] focus:border-transparent outline-none transition-all bg-gray-50/50 font-medium text-gray-700"
                                >
                                    <option value="">-- Choose from List --</option>
                                    {citizens.map(c => (
                                        <option key={c.cardNumber} value={c.cardNumber}>
                                            {c.headOfFamilyName} ({c.cardNumber})
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <div className="relative py-2">
                                <div className="absolute inset-0 flex items-center">
                                    <span className="w-full border-t border-gray-100"></span>
                                </div>
                                <div className="relative flex justify-center text-[10px] uppercase font-bold tracking-widest">
                                    <span className="bg-white px-4 text-gray-400">or Manual Search</span>
                                </div>
                            </div>

                            <div className="flex gap-3">
                                <input
                                    type="text"
                                    maxLength={16}
                                    value={cardNumber}
                                    onChange={e => setCardNumber(e.target.value)}
                                    className="flex-1 px-5 py-3.5 border border-gray-100 rounded-xl focus:ring-2 focus:ring-[#003D82] focus:border-transparent outline-none transition-all font-mono bg-gray-50/50 text-gray-700"
                                    placeholder="Enter Card ID manually"
                                />
                                <button
                                    onClick={handleSearch}
                                    disabled={loading}
                                    className="px-8 py-3.5 bg-[#003D82] text-white rounded-xl font-bold uppercase tracking-widest text-[11px] hover:bg-[#002A5C] transition-all shadow-lg active:scale-95 disabled:bg-gray-300"
                                >
                                    {loading ? '...' : 'Verify'}
                                </button>
                            </div>
                        </div>
                    </div>
                </div>

                {/* RIGHT COLUMN: DETAILS & SELECTION */}
                <div className="space-y-6">
                    {citizenData ? (
                        <div className="bg-white rounded-2xl shadow-sm border border-gray-100 p-8 animate-in slide-in-from-right-4 duration-500">
                            <div className="text-xs font-bold text-gray-400 uppercase tracking-widest mb-6">Citizen Details</div>

                            <div className="rounded-2xl p-6 border border-gray-50 bg-gray-50/30 mb-8 grid grid-cols-2 gap-y-6 gap-x-6">
                                <div>
                                    <p className="text-[10px] font-bold text-gray-400 uppercase mb-1 tracking-widest">Ration Card Number</p>
                                    <p className="text-sm font-bold text-[#1A1A2E]">{citizenData.cardNumber}</p>
                                </div>
                                <div>
                                    <p className="text-[10px] font-bold text-gray-400 uppercase mb-1 tracking-widest">Head of Family</p>
                                    <p className="text-sm font-bold text-[#1A1A2E]">{citizenData.headOfFamilyName}</p>
                                </div>
                                <div>
                                    <p className="text-[10px] font-bold text-gray-400 uppercase mb-1 tracking-widest">Family Members Count</p>
                                    <p className="text-2xl font-black text-[#003D82] leading-none mt-1">{citizenData.familyMemberCount}</p>
                                </div>
                                <div>
                                    <p className="text-[10px] font-bold text-gray-400 uppercase mb-1 tracking-widest">Residential Area</p>
                                    <p className="text-[11px] font-semibold text-gray-600 leading-relaxed">{citizenData.address}</p>
                                </div>
                            </div>

                            <div className="space-y-6">
                                <div>
                                    <label className="block text-[10px] font-bold text-gray-400 uppercase mb-4 tracking-widest">Grain Type</label>
                                    <div className="space-y-3">
                                        {entitlements.map(e => {
                                            const name = e.grain || e.Grain;
                                            const isSelected = selectedGrains.includes(name);
                                            return (
                                                <div
                                                    key={e.entitlementId}
                                                    onClick={() => handleGrainToggle(name)}
                                                    className={`group flex items-center justify-between p-4 rounded-xl border-2 transition-all cursor-pointer ${isSelected
                                                        ? 'border-green-500 bg-green-50/30'
                                                        : 'border-gray-50 bg-white hover:border-gray-200'
                                                        }`}
                                                >
                                                    <div className="flex items-center gap-4">
                                                        <div className={`w-6 h-6 rounded-md border-2 flex items-center justify-center transition-all ${isSelected ? 'bg-green-500 border-green-500' : 'border-gray-200 bg-white'
                                                            }`}>
                                                            {isSelected && (
                                                                <svg className="w-4 h-4 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                                                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={3} d="M5 13l4 4L19 7" />
                                                                </svg>
                                                            )}
                                                        </div>
                                                        <span className={`text-sm font-bold uppercase tracking-wide ${isSelected ? 'text-green-700' : 'text-gray-500'}`}>
                                                            {name}
                                                        </span>
                                                    </div>
                                                    <span className={`text-sm font-bold ${isSelected ? 'text-green-600' : 'text-gray-400'}`}>
                                                        {getGrainDetails(name)} KGs
                                                    </span>
                                                </div>
                                            );
                                        })}
                                    </div>
                                </div>

                                {selectedGrains.length > 0 && (
                                    <div className="bg-[#003D82] rounded-xl p-6 text-white shadow-xl animate-in zoom-in-95 duration-200">
                                        <div className="text-[10px] font-bold uppercase tracking-widest mb-4 opacity-70">Total Summary</div>
                                        <div className="space-y-2">
                                            {selectedGrains.map(name => (
                                                <div key={name} className="flex justify-between items-center text-xs font-bold uppercase tracking-wide">
                                                    <span>{name}</span>
                                                    <span>{getGrainDetails(name)} kg</span>
                                                </div>
                                            ))}
                                        </div>
                                    </div>
                                )}

                                <button
                                    onClick={handleDistributeClick}
                                    disabled={otpLoading || selectedGrains.length === 0}
                                    className="w-full py-5 bg-green-700 text-white rounded-xl font-black text-xs hover:bg-green-600 transition-all shadow-xl active:scale-95 uppercase tracking-[0.2em] disabled:bg-gray-100 disabled:text-gray-400 disabled:shadow-none mt-2"
                                >
                                    {otpLoading ? 'Generating OTP...' : 'Generate OTP for Selected'}
                                </button>
                            </div>
                        </div>
                    ) : (
                        <div className="h-full min-h-[500px] border-2 border-dashed border-gray-100 rounded-3xl flex flex-col items-center justify-center text-center p-12 bg-gray-50/20">
                            <div className="w-16 h-16 bg-gray-50 rounded-full flex items-center justify-center mb-6">
                                <svg className="w-8 h-8 text-gray-200" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                                </svg>
                            </div>
                            <h4 className="text-[11px] font-black text-gray-300 uppercase tracking-[0.3em]">Pending Citizen Selection</h4>
                        </div>
                    )}
                </div>
            </div>

            {/* OTP VERIFICATION MODAL */}
            {showOtpModal && (
                <div className="fixed inset-0 bg-black/40 backdrop-blur-md flex items-center justify-center z-50 p-4 animate-in fade-in duration-300">
                    <div className="bg-white rounded-[2rem] p-10 w-full max-w-sm shadow-2xl border border-gray-50">
                        <div className="text-center mb-10">
                            {/* <div className="w-16 h-16 bg-blue-50 rounded-2xl flex items-center justify-center mx-auto mb-6">
                                <svg className="w-8 h-8 text-[#003D82]" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
                                </svg>
                            </div> */}
                            <h2 className="text-xl font-black text-[#1A1A2E] tracking-tight mb-2">OTP Verification</h2>
                            <p className="text-[11px] text-gray-400 font-bold uppercase tracking-wider leading-relaxed">
                                Sent to:<br />
                                <span className="text-black text-sm font-bold lowercase">{citizenData.citizenEmail}</span>
                            </p>
                        </div>

                        <div className="space-y-8">
                            <div>
                                <input
                                    type="text"
                                    maxLength={6}
                                    value={otp}
                                    onChange={e => setOtp(e.target.value)}
                                    className="w-full px-4 py-4 border-2 border-gray-50 rounded-2xl text-center text-2xl font-black tracking-[0.4em] focus:ring-2 focus:ring-[#003D82] focus:border-transparent outline-none transition-all shadow-inner bg-gray-50/50 text-[#1A1A2E]"
                                    placeholder="000000"
                                />
                                {otpError && (
                                    <div className="flex items-center justify-center gap-2 mt-4 text-red-500">
                                        <svg className="w-3 h-3" fill="currentColor" viewBox="0 0 20 20">
                                            <path fillRule="evenodd" d="M18 10a8 8 0 11-16 0 8 8 0 0116 0zm-7 4a1 1 0 11-2 0 1 1 0 012 0zm-1-9a1 1 0 00-1 1v4a1 1 0 102 0V6a1 1 0 00-1-1z" clipRule="evenodd" />
                                        </svg>
                                        <p className="text-[10px] font-black uppercase tracking-widest">{otpError}</p>
                                    </div>
                                )}
                            </div>

                            <div className="flex flex-col gap-3">
                                <button
                                    onClick={verifyOtpAndDistribute}
                                    className="w-full py-4 bg-[#003D82] text-white rounded-2xl font-bold text-[11px] uppercase tracking-widest hover:bg-[#002A5C] transition-all shadow-xl shadow-blue-900/10 active:scale-95"
                                >
                                    Verify & Complete
                                </button>
                                <button
                                    onClick={() => setShowOtpModal(false)}
                                    className="w-full py-3 text-[10px] font-black text-gray-300 uppercase tracking-widest hover:text-red-500 transition-colors"
                                >
                                    Cancel Transaction
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
};

export default DistributeRation;
