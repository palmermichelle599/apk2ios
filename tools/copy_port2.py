import os, shutil, sys

BASE = r"F:\.AI\DSH 工作夹\FL\work\apk2ios"
SRC186 = os.path.join(BASE, "src11_186")
SRC187 = os.path.join(BASE, "src11_187")
PORT = os.path.join(BASE, "port")

EXCLUDE_DIRS_LIB = {
    "Microsoft.Maui.Controls", "Microsoft.Maui.Controls.Generated",
    "TouchSocket.Core", "Properties", "CommunityToolkit.Mvvm.ComponentModel.__Internals",
}
EXCLUDE_DIRS_APP = {
    "Microsoft.Maui.Controls", "Microsoft.Maui.Controls.Generated",
    "TouchSocket.Core", "Properties",
}
EXCLUDE_FILES_APP = {"MainActivity.cs", "MainApplication.cs", "Resource.cs"}

def copy_tree(src, dst, exclude_dirs, exclude_files=()):
    n = 0
    for root, dirs, files in os.walk(src):
        rel = os.path.relpath(root, src)
        parts = [] if rel == "." else rel.split(os.sep)
        if parts and parts[0] in exclude_dirs:
            dirs[:] = []
            continue
        for f in files:
            if f in exclude_files or not f.endswith(".cs"):
                continue
            d = os.path.join(dst, *parts, f) if parts else os.path.join(dst, f)
            os.makedirs(os.path.dirname(d), exist_ok=True)
            shutil.copy2(os.path.join(root, f), d)
            n += 1
    return n

for sub in ("maui_public_lib", "HeCai"):
    p = os.path.join(PORT, sub)
    if os.path.isdir(p):
        shutil.rmtree(p)

n1 = copy_tree(SRC186, os.path.join(PORT, "maui_public_lib"), EXCLUDE_DIRS_LIB)
n2 = copy_tree(SRC187, os.path.join(PORT, "HeCai"), EXCLUDE_DIRS_APP, EXCLUDE_FILES_APP)
print("lib files", n1, "app files", n2)
