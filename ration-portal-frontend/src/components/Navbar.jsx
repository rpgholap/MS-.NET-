import { NavLink } from "react-router-dom";

export const Navbar = () => {
    const linkClass = ({ isActive }) =>
        isActive
            ? "text-yellow-300 font-semibold"
            : "hover:text-yellow-300";

    return (
        <>
            <nav className="bg-green-700 text-white px-6 py-4 flex justify-between items-center">
                <h1 className="text-xl font-bold">Ration Portal</h1>

                <div className="space-x-6">
                    <NavLink to="/" className={linkClass}>Home</NavLink>
                    <NavLink to="/about" className={linkClass}>About</NavLink>
                    <NavLink to="/contact" className={linkClass}>Contact</NavLink>
                    <NavLink to="/login" className={linkClass}>Login</NavLink>
                    <NavLink to="/register" className={linkClass}>Register</NavLink>
                </div>
            </nav>


            <div className="bg-yellow-300 text-black py-2 text-sm font-medium">
                <marquee>
                    Important Notice : All Users Must Register on Ration Portal Before 03/01/2026
                </marquee>
            </div>
        </>
    );
};
