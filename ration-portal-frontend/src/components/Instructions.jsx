export const Notices = () => {
    return (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6 p-6">

            <div className="bg-white shadow-md p-4 rounded">
                <h3 className="text-xl font-bold mb-3">📢 Notices</h3>
                <ul className="list-disc pl-5 space-y-2">
                    <li>Ration distribution starts from 1st of every month</li>
                    <li>Carry original ration card</li>
                    <li>Biometric verification mandatory</li>
                </ul>
            </div>

            <div className="bg-white shadow-md p-4 rounded">
                <h3 className="text-xl font-bold mb-3">📜 Instructions</h3>
                <ul className="list-disc pl-5 space-y-2">
                    <li>Update family details regularly</li>
                    <li>Collect ration from assigned shop only</li>
                    <li>Report issues to Admin</li>
                </ul>
            </div>

        </div>
    );
};

export default Notices;
