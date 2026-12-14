import {Label} from "../components/ui/label.tsx";
import {Input} from "../components/ui/input.tsx";
import {ArrowRight} from "lucide-react";
import {type FormEvent, useEffect, useState} from "react";
import {api} from "../api/client.ts";
import {useAuth} from "@/components/authProvider.tsx";
import {useNavigate} from "react-router";
import cover from "@/assets/cover.avif"
import logo from "@/assets/logo.svg"



export function LoginView() {

    const [email, setEmail] = useState<string>("");
    const [password, setPassword] = useState<string>("");
    const [error, setError] = useState<string | null>(null);
    const [signingIn, setSigningIn] = useState(false);
    const {user, refresh} = useAuth();
    const navigate = useNavigate();

    // Skift til dashboard, når login er lykkedes
    useEffect(() => {
        if (user) navigate("/dashboard");
    }, [user]);

    const handleLogin = async (e: FormEvent) => {
        e.preventDefault(); // undgå at siden genindlæses
        setError(null);
        setSigningIn(true);
        try {
            await api.api.authLogin({email: email, password: password});
            await refresh();
        }
        catch (err: any) {
            // Den genererede klient kaster svaret med status. Svarer serveren slet ikke, er der ingen status.
            const status = err?.status;
            if (status === 401) setError("Wrong email or password");
            else if (status === 403) setError("This account has been deactivated");
            else setError("Could not reach the server. It may be starting up – please try again in a minute.");
        }
        finally {
            setSigningIn(false);
        }
    }

    return (
        <div className="flex w-screen h-full bg-transparent">

            <div className="relative hidden md:block flex-1 overflow-hidden">
                <img src={cover} alt="..." className="absolute inset-0 size-full object-cover object-left blur-xs" />
                <div className="absolute inset-0 bg-[#CB6B4E]/50 mix-blend-multiply" />

                {/* content on top of the tint */}
                <div className="relative flex h-full flex-col justify-between p-14">
                    <div className="flex w-fit">
                        <img src={logo}/>
                    </div>

                    <div className="flex flex-col gap-3">
                        <h2 className="max-w-lg text-4xl font-medium leading-tight text-[#FDF9F0]">Plan your time off, together.</h2>
                        <p className="max-w-md text-base text-[#E8D9C8]">Request holiday, check your balance and see your schedule in one place.</p>
                    </div>
                </div>
            </div>

            <div className="relative flex flex-col justify-center items-center w-3/7 h-full bg-[#FFFAF0]">
                <form onSubmit={handleLogin} className="flex flex-col w-125 gap-12">
                    <div className="flex flex-col w-full gap-4">
                        <Label className="text-4xl text-[#0F2338] font-normal">Welcome back</Label>
                        <Label className="text-xl text-[#516080]">Sign in with your email</Label>
                    </div>
                    <div className="flex flex-col w-full gap-4">
                        <div className="flex flex-col w-full gap-2">
                            <Label className="text-[#0F2338] font-bold">Work email</Label>
                            <Input type="email" value={email} onChange={e => setEmail(e.target.value)} className="border-2 border-[#EBE3D5] h-10 focus-visible:ring-[#ce6b4c] text-[#0F2338] transition-all"/>
                        </div>
                        <div className="flex flex-col w-full gap-2">
                            <Label className="text-[#0F2338] font-bold">Password</Label>
                            <Input type="password" value={password} onChange={e => setPassword(e.target.value)} className="border-2 border-[#EBE3D5] h-10 focus-visible:ring-[#ce6b4c] text-[#0F2338] transition-all"/>
                        </div>
                        {error && <p role="alert" className="text-sm text-destructive-fg bg-destructive-bg rounded-lg px-3 py-2">{error}</p>}
                    </div>
                    <button type="submit" disabled={signingIn} className="flex justify-center items-center w-full h-10 bg-[#ce6b4c] text-primary-foreground font-semibold text-sm rounded-lg gap-3 disabled:opacity-60"><ArrowRight/>{signingIn ? "Signing in…" : "Sign In"}</button>
                    <div className="flex w-full justify-center">
                        <Label className="text-muted-foreground">Forgot password? Ask an administrator to reset it.</Label>
                    </div>
                </form>

                <p className="absolute bottom-8 text-muted-foreground text-xs">Business Esbjerg Holiday Planner</p>

            </div>
        </div>
    );
}