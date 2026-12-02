import "./index.css";
import {Route, Routes} from "react-router";
import {LoginView} from "./pages/login.tsx";
import { PendingApprovalsPage } from "./pages/PendingApprovalsPage";
import {AppLayout} from "./components/appLayout.tsx";
import {UserManagementView} from "./pages/usermanagement.tsx";
import {HelpPage} from "./pages/helpandpolicy.tsx";
import {routes} from "@/components/app-sidebar.tsx";
import {RequireAuth} from "./components/requireAuth.tsx";
import RequireRole from "./components/RequireRole.tsx";
import EmployeeOnly from "./components/EmployeeOnly.tsx";
import {Roles} from "@/api/Api.ts";
import {RequestHolidayView} from "./pages/requestHoliday.tsx";
import {ParametersView} from "./pages/parameters.tsx";
import {EmployeeOverviewView} from "./pages/employeeOverview.tsx";
import {MyRequestsView} from "./pages/myRequests.tsx";
import {DashboardView} from "./pages/dashboard.tsx";
import {DaysOffView} from "./pages/daysOff.tsx";
import {AccountSettingsView} from "./pages/account.tsx";

export function App() {
    return (
        <div className="flex justify-center items-center w-full h-screen bg-background">
            <Routes>
                <Route path={"/login"} element={<LoginView/>}/>

                <Route element={<RequireAuth/>}>
                    <Route element={<AppLayout/>}>
                        <Route element={<EmployeeOnly/>}>
                            <Route path={routes.dashboard} element={<DashboardView/>}/>
                            <Route path={routes.requestHolidays} element={<RequestHolidayView/>}/>
                            <Route path={routes.myRequests} element={<MyRequestsView/>}/>
                        </Route>
                        <Route path={routes.helpAndPolicies} element={<HelpPage/>}/>
                        <Route path={routes.accountSettings} element={<AccountSettingsView/>}/>

                        <Route element={<RequireRole min={Roles.Accountant}/>}>
                            <Route path={routes.pendingApprovals} element={<PendingApprovalsPage/>}/>
                            <Route path={routes.employeeOverview} element={<EmployeeOverviewView/>}/>
                        </Route>

                        <Route element={<RequireRole min={Roles.Admin}/>}>
                            <Route path={routes.userManagement} element={<UserManagementView/>}/>
                            <Route path={routes.parameters} element={<ParametersView/>}/>
                            <Route path={routes.daysOff} element={<DaysOffView/>}/>
                        </Route>

                        <Route path={routes.pendingApprovals} element={<PendingApprovalsPage/>}/>
                        <Route path={routes.employeeOverview} element={<EmployeeOverviewView/>}/>
                        <Route path={routes.userManagement} element={<UserManagementView/>}/>
                        <Route path={routes.parameters} element={<ParametersView/>}/>
                    </Route>
                </Route>
            </Routes>
        </div>
    );
}

export default App;
