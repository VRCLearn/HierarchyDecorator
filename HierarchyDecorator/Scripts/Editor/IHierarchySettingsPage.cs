// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
namespace VRCLearn.HierarchyDecorator.Editor
{
    /// <summary>
    /// Implement in a concrete Editor class with a public parameterless constructor.
    /// The page owns its data and draws IMGUI controls in HierarchyDecorator preferences.
    /// </summary>
    public interface IHierarchySettingsPage
    {
        string Title { get; }
        int Order { get; }
        void Draw();
    }
}
