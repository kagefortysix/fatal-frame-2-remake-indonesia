fn main() {
    if std::env::var("CARGO_CFG_TARGET_OS").as_deref() == Ok("windows") {
        let mut res = winresource::WindowsResource::new();
        res.set_icon("../installer/assets/app.ico");
        res.set("ProductName", "FATAL FRAME II Remake - Mod Bahasa Indonesia");
        res.set(
            "FileDescription",
            "Installer Mod Bahasa Indonesia FATAL FRAME II: Crimson Butterfly REMAKE (v1.04)",
        );
        res.set("CompanyName", "kagefortysix");
        res.set("LegalCopyright", "Copyright (c) 2026 kagefortysix");
        res.set("ProductVersion", "1.0.0.0");
        res.set("FileVersion", "1.0.0.0");
        res.compile().expect("Failed to compile Windows resources");
    }
}
