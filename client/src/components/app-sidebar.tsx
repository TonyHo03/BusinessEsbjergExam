import * as React from "react"

import {NavEmployee} from "./nav-employee.tsx"
import {NavAccounting} from "./nav-accounting.tsx"
import {NavAdmin} from "./nav-admin.tsx";
import {NavUser} from "@/components/nav-user"
import {
    Sidebar,
    SidebarContent,
    SidebarFooter,
    SidebarHeader, SidebarMenu, SidebarMenuButton, SidebarMenuItem,
    SidebarRail,
    SidebarSeparator,
} from "@/components/ui/sidebar"
import {
    CalendarOff,
    CalendarPlus,
    CircleCheck,
    CircleHelp,
    LayoutDashboard,
    ListChecks,
    SlidersHorizontal,
    User,
    Users
} from "lucide-react"
import {useAuth} from "@/components/authProvider.tsx";
import {NavLink} from "react-router";
import logo from "../assets/logo.svg";
import {Roles} from "@/api/Api.ts";
import {hasRole} from "@/lib/utils.ts";
import {Separator} from "@/components/ui/separator.tsx";

export const routes = {
    dashboard: "/dashboard",
    requestHolidays: "/request-holidays",
    myRequests: "/my-requests",
    pendingApprovals: "/approvals",
    employeeOverview: "/employee-overview",
    userManagement: "/usermanagement",
    parameters: "/parameters",
    daysOff: "/days-off",
    helpAndPolicies: "/help",
    accountSettings: "/account"
}

export function AppSidebar({ ...props }: React.ComponentProps<typeof Sidebar>) {

    const {user} = useAuth();

    const employeeItems = [
        {title: "Dashboard", url: routes.dashboard, icon: <LayoutDashboard/>},
        {title: "Request Holidays", url: routes.requestHolidays, icon: <CalendarPlus/>},
        {title: "My requests", url: routes.myRequests, icon: <ListChecks/>}
    ]

    const accountingItems = [
        {title: "Pending Approvals", url: routes.pendingApprovals, icon: <CircleCheck/>},
        {title: "Employee overview", url: routes.employeeOverview, icon: <Users/>}
    ]

    const adminItems = [
        {title: "User Management", url: routes.userManagement, icon: <User/>},
        {title: "Parameters", url: routes.parameters, icon: <SlidersHorizontal/>},
        {title: "Days off", url: routes.daysOff, icon: <CalendarOff/>}
    ]

    return (
        <Sidebar collapsible="icon" {...props}>
            <SidebarHeader className="px-4 pt-6 gap-6">
                {/* Bredde og højde fra SVG'en, så browseren reserverer pladsen, før billedet er hentet */}
                <img src={logo} alt="Business Esbjerg" width={120} height={44} className="h-9 w-auto self-start"/>
                <p className="group-data-[collapsible=icon]:hidden">Holiday Planner</p>
            </SidebarHeader>
            <SidebarContent className="flex items-center gap-4">
                {/* Accountant- og system owner-kontiene har ingen ferie, så kun medarbejdere ser deres egne sider */}
                {user?.role === Roles.Employee && <NavEmployee items={employeeItems}/>}
                {hasRole(user?.role, Roles.Accountant) && <NavAccounting items={accountingItems}/>}
                {hasRole(user?.role, Roles.Admin) && <NavAdmin items={adminItems}/>}
            </SidebarContent>
            <SidebarFooter>
                {/* Et listepunkt skal ligge i en liste, så skærmlæsere læser det rigtigt op */}
                <SidebarMenu>
                    <SidebarMenuItem>
                        <SidebarMenuButton render={<a href={"/help"} />}>
                            <CircleHelp/>
                            <span>Help &amp; company policy</span>
                        </SidebarMenuButton>
                    </SidebarMenuItem>
                </SidebarMenu>
                <SidebarSeparator className="h-px bg-sidebar-foreground!"/>
                <NavUser user={{name: user?.name!, email: user?.email!}} />
            </SidebarFooter>
            <SidebarRail />
        </Sidebar>
    )
}