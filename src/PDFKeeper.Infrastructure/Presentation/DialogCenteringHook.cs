// *****************************************************************************
// * PDFKeeper -- Open Source PDF Document Management
// * Copyright (C) 2009-2026 Robert F. Frasca
// *
// * This file is part of PDFKeeper.
// *
// * PDFKeeper is free software: you can redistribute it and/or modify it
// * under the terms of the GNU General Public License as published by the
// * Free Software Foundation, either version 3 of the License, or (at your
// * option) any later version.
// *
// * PDFKeeper is distributed in the hope that it will be useful, but WITHOUT
// * ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or
// * FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for
// * more details.
// *
// * You should have received a copy of the GNU General Public License along
// * with PDFKeeper. If not, see <https://www.gnu.org/licenses/>.
// *****************************************************************************

using PDFKeeper.Infrastructure.Common;
using System;

namespace PDFKeeper.Infrastructure.Presentation
{
    /// <summary>
    /// Installs a temporary Win32 CBT hook to center newly created dialogs relative to their
    /// owner windows.
    /// </summary>
    internal static class DialogCenteringHook
    {
        private static NativeMethods.HookProc hookProc;
        private static IntPtr hookHandle;
        private static IntPtr ownerHandle;

        /// <summary>
        /// Installs a thread-level CBT hook to center the next activated dialog over the specified
        /// owner window.
        /// </summary>
        /// <param name="owner">
        /// The handle of the owner window.
        /// </param>
        internal static void InstallHook(IntPtr owner)
        {
            ownerHandle = owner;
            hookProc = HookCallback;
            hookHandle = NativeMethods.SetWindowsHookEx(
                NativeMethods.WH_CBT,
                hookProc,
                IntPtr.Zero,
                NativeMethods.GetCurrentThreadId());
        }

        /// <summary>
        /// Handles the CBT activate hook event, repositions the target window, and
        /// removes the hook.
        /// </summary>
        /// <param name="code">
        /// The hook code indicating the type of event.
        /// </param>
        /// <param name="wParam">
        /// The window handle of the activated window.
        /// </param>
        /// <param name="lParam">
        /// Additional event-specific data.
        /// </param>
        /// <returns>
        /// The result returned by the next hook in the chain.
        /// </returns>
        private static IntPtr HookCallback(int code, IntPtr wParam, IntPtr lParam)
        {
            if (code == NativeMethods.HCBT_ACTIVATE)
            {
                NativeMethods.GetWindowRect(ownerHandle, out NativeMethods.RECT ownerRect);
                NativeMethods.GetWindowRect(wParam, out NativeMethods.RECT msgRect);
                int msgWidth = msgRect.Right - msgRect.Left;
                int msgHeight = msgRect.Bottom - msgRect.Top;
                int x = ownerRect.Left + (ownerRect.Right - ownerRect.Left - msgWidth) / 2;
                int y = ownerRect.Top + (ownerRect.Bottom - ownerRect.Top - msgHeight) / 2;
                NativeMethods.MoveWindow(wParam, x, y, msgWidth, msgHeight, true);
                NativeMethods.UnhookWindowsHookEx(hookHandle);
            }

            return NativeMethods.CallNextHookEx(hookHandle, code, wParam, lParam);
        }
    }
}
