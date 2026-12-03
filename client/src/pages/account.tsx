import {Label} from "@/components/ui/label.tsx";
import {Separator} from "@/components/ui/separator.tsx";
import {Card, CardContent} from "../components/ui/card.tsx";
import {Input} from "@/components/ui/input.tsx";
import {Button} from "@/components/ui/button.tsx";
import {Avatar, AvatarFallback} from "@/components/ui/avatar.tsx";
import {initials} from "../components/nav-user.tsx";
import * as React from "react";
import {useEffect, useState} from "react";
import {api} from "@/api/client.ts";
import {useAuth} from "../components/authProvider.tsx";
import type {WorkSchedulesResponse} from "@/api/Api.ts";
import {Table, TableBody, TableCell, TableHead, TableHeader, TableRow} from "@/components/ui/table.tsx";
import {formatDate, formatHours} from "@/lib/format.ts";

const WEEKDAYS = ["monday", "tuesday", "wednesday", "thursday", "friday"] as const;

const toMinutes = (t: string) => {
    const [h, m] = t.split(":").map(Number);
    return h! * 60 + m!;
};

export function AccountSettingsView() {

    return (
        <div className="flex flex-col w-full h-full p-12 gap-4">
            <Label className="text-[#0F2338] text-3xl font-normal">Account settings</Label>
            <Label className="text-[#516080]">Manage your own details and password.</Label>
            <Separator className="h-px"/>
            <div className="flex flex-col gap-6 max-w-350 py-8">
                <div className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,440px),1fr))] gap-6 items-start">
                    <ProfileCard/>
                    <PasswordCard/>
                </div>
                <WorkScheduleCard/>
            </div>
        </div>
    );
}

function ProfileCard() {

    const {user, refresh} = useAuth();

    const [name, setName] = useState<string>("");
    const [workSchedule, setWorkSchedule] = useState<WorkSchedulesResponse | null>(null);

    const [submitting, setSubmitting] = useState<boolean>(false);
    const [error, setError] = useState<string | null>(null);
    const [saved, setSaved] = useState<boolean>(false);

    useEffect(() => {
        setName(user?.name ?? "");
        api.api.workSchedulesGet({employeeId: user?.id!}).then(setWorkSchedule).catch(err => console.log(err));

    }, [user]);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setSubmitting(true);
        setError(null);
        setSaved(false);
        try {
            await api.api.userUpdateMe({name});
            await refresh();
            setSaved(true);
        } catch (err: any) {
            const problem = await err?.json?.().catch(() => null);
            setError(problem?.title ?? "Could not save the changes. Try again.");
        } finally {
            setSubmitting(false);
        }
    }

    return (
        <Card>
            <CardContent className="flex flex-col gap-6">
                <div className="flex flex-col gap-1.5">
                    <p className="text-base font-semibold text-[#023459]">Profile</p>
                    <p className="text-sm text-muted-foreground">Your name is shown to colleagues.</p>
                </div>

                <form onSubmit={handleSubmit} className="grid gap-5">
                    <div className="flex items-center gap-4">
                        <Avatar className="size-14">
                            <AvatarFallback className="bg-muted text-lg font-medium text-[#023459]">
                                {initials(name)}
                            </AvatarFallback>
                        </Avatar>
                        <span className="text-xs text-muted-foreground">Your initials are generated from your name.</span>
                    </div>

                    <div className="grid gap-2">
                        <Label htmlFor="name">Name</Label>
                        <Input id="name" value={name} onChange={e => setName(e.target.value)} required />
                    </div>
                    <div className="grid gap-2">
                        <Label htmlFor="email">Email</Label>
                        <Input id="email" value={user?.email ?? ""} disabled />
                    </div>
                    <div className="flex gap-4">
                        <div className="grid gap-2 flex-1">
                            <Label htmlFor="role">Role</Label>
                            <Input id="role" value={user?.role ?? ""} disabled />
                        </div>
                        <div className="grid gap-2 flex-1">
                            <Label htmlFor="startDate">Start date</Label>
                            <Input id="startDate" value={workSchedule?.employeeStartDate ? new Date(workSchedule.employeeStartDate).toLocaleDateString("en-GB", {day: "numeric", month: "long", year: "numeric"}) : ""} disabled />
                        </div>
                    </div>
                    <p className="text-xs text-muted-foreground">Email, role and start date are managed by an administrator.</p>

                    {error && <p className="text-sm text-destructive">{error}</p>}
                    {saved && <p className="text-sm text-success-fg">Changes saved.</p>}

                    <div className="flex justify-end gap-3">
                        <Button variant="outline" type="button" onClick={() => {setName(user?.name ?? ""); setError(null); setSaved(false);}}>Discard</Button>
                        <Button type="submit" disabled={submitting || name.trim() === user?.name}>Save changes</Button>
                    </div>
                </form>
            </CardContent>
        </Card>
    );
}

function PasswordCard() {

    const [currentPassword, setCurrentPassword] = useState<string>("");
    const [newPassword, setNewPassword] = useState<string>("");
    const [confirmPassword, setConfirmPassword] = useState<string>("");

    const [submitting, setSubmitting] = useState<boolean>(false);
    const [error, setError] = useState<string | null>(null);
    const [changed, setChanged] = useState<boolean>(false);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError(null);
        setChanged(false);

        if (newPassword !== confirmPassword) {
            setError("The new passwords do not match.");
            return;
        }

        setSubmitting(true);
        try {
            await api.api.userChangePassword({currentPassword, newPassword});
            setCurrentPassword("");
            setNewPassword("");
            setConfirmPassword("");
            setChanged(true);
        } catch (err: any) {
            const problem = await err?.json?.().catch(() => null);
            setError(problem?.title ?? "Could not change the password. Check your current password.");
        } finally {
            setSubmitting(false);
        }
    }

    return (
        <Card>
            <CardContent className="flex flex-col gap-6">
                <div className="flex flex-col gap-1.5">
                    <p className="text-base font-semibold text-[#023459]">Password</p>
                    <p className="text-sm text-muted-foreground">Choose a password only you know. If you forget it, ask an administrator to reset it.</p>
                </div>

                <form onSubmit={handleSubmit} className="grid gap-5">
                    <div className="grid gap-2">
                        <Label htmlFor="currentPassword">Current password</Label>
                        <Input id="currentPassword" type="password" autoComplete="current-password"
                               value={currentPassword} onChange={e => setCurrentPassword(e.target.value)} required />
                    </div>
                    <div className="grid gap-2">
                        <Label htmlFor="newPassword">New password</Label>
                        <Input id="newPassword" type="password" autoComplete="new-password" minLength={12}
                               value={newPassword} onChange={e => setNewPassword(e.target.value)} required />
                        <p className="text-xs text-muted-foreground">At least 8 characters.</p>
                    </div>
                    <div className="grid gap-2">
                        <Label htmlFor="confirmPassword">Confirm new password</Label>
                        <Input id="confirmPassword" type="password" autoComplete="new-password" minLength={12}
                               value={confirmPassword} onChange={e => setConfirmPassword(e.target.value)} required />
                    </div>

                    {error && <p className="text-sm text-destructive">{error}</p>}
                    {changed && <p className="text-sm text-success-fg">Password updated.</p>}

                    <div className="flex justify-end">
                        <Button type="submit" disabled={submitting}>Update password</Button>
                    </div>
                </form>
            </CardContent>
        </Card>
    );
}

const day10 = (s?: string | null) => (s ?? "").slice(0, 10);

function WorkScheduleCard() {

    const {user} = useAuth();

    const [response, setResponse] = useState<WorkSchedulesResponse | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        if (!user?.id) return;
        api.api.workSchedulesGet({employeeId: user.id})
            .then(setResponse)
            .catch(() => setError("Could not load your work schedule."))
            .finally(() => setLoading(false));
    }, [user?.id]);

    const today = new Date().toLocaleDateString("sv-SE");
    const schedules = response?.schedules ?? [];

    const current = schedules.find(s => day10(s.effectiveFrom) <= today && (!s.effectiveTo || today <= day10(s.effectiveTo)));
    const upcoming = schedules
        .filter(s => day10(s.effectiveFrom) > today)
        .sort((a, b) => day10(a.effectiveFrom).localeCompare(day10(b.effectiveFrom)))[0];

    const rows = WEEKDAYS.map(day => {
        const t = current?.[day];
        const hours = t ? (toMinutes(t.end!) - toMinutes(t.start!)) / 60 : 0;
        return {day, start: t?.start?.slice(0, 5), end: t?.end?.slice(0, 5), hours};
    });
    const weekly = rows.reduce((sum, r) => sum + r.hours, 0);

    return (
        <Card>
            <CardContent className="flex flex-col gap-6">
                <div className="flex flex-col gap-1.5">
                    <p className="text-base font-semibold text-[#023459]">Work schedule</p>
                    <p className="text-sm text-muted-foreground">
                        Your regular working hours. Holiday requests are calculated from these.
                        {current && ` Effective from ${formatDate(current.effectiveFrom!)}.`}
                    </p>
                </div>

                {loading && <p className="text-sm text-muted-foreground">Loading...</p>}
                {error && <p className="text-sm text-destructive">{error}</p>}
                {!loading && !error && !current && (
                    <p className="text-sm text-muted-foreground">No work schedule has been set up for you yet. Ask an administrator.</p>
                )}

                {current && (
                    <div className="border rounded-xl bg-card">
                        <Table>
                            <TableHeader className="bg-muted! rounded-t-xl overflow-hidden!">
                                <TableRow>
                                    <TableHead>Day</TableHead>
                                    <TableHead>Start</TableHead>
                                    <TableHead>End</TableHead>
                                    <TableHead className="text-right">Hours</TableHead>
                                </TableRow>
                            </TableHeader>
                            <TableBody className="[&_td]:py-3 [&_td]:text-[#023459]">
                                {rows.map(r => (
                                    <TableRow key={r.day}>
                                        <TableCell className="capitalize">{r.day}</TableCell>
                                        <TableCell>{r.start ?? "—"}</TableCell>
                                        <TableCell>{r.end ?? "—"}</TableCell>
                                        <TableCell className="text-right">{r.hours > 0 ? formatHours(r.hours) : "Day off"}</TableCell>
                                    </TableRow>
                                ))}
                                <TableRow>
                                    <TableCell className="font-medium" colSpan={3}>Total per week</TableCell>
                                    <TableCell className="text-right font-medium">{formatHours(weekly)}</TableCell>
                                </TableRow>
                            </TableBody>
                        </Table>
                    </div>
                )}

                {upcoming && (
                    <p className="text-xs text-muted-foreground">
                        A new schedule takes effect on {formatDate(upcoming.effectiveFrom!)}.
                    </p>
                )}
            </CardContent>
        </Card>
    );
}