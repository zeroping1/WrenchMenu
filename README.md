# Wrench Menu Installer

The current build uses a red-orange accent theme. The mod's existing options and behavior are preserved.

Pokreni `WrenchMenuInstaller.exe`, izaberi folder koji sadrži `Red Life.exe`, pa klikni **Install Wrench Menu**. Igra mora biti zatvorena.

Installer u sebe ugrađuje `WrenchMenu.dll`. Ako u odabranom folderu nema MelonLoader instalacije, preuzima zvanični MelonLoader 0.7.3 x64 paket sa GitHub Releases i instalira ga. Zatim kopira mod u `Mods\WrenchMenu.dll`. Za novu instalaciju potrebna je internet veza; za postojeću MelonLoader instalaciju dovoljna je lokalna kopija.

Posle instalacije pokreni Red Life i pritisni **F1**. Installer cilja Windows i traži `Red Life.exe` i `Red Life_Data` u izabranom folderu. Napravljen je kao .NET Framework 4.x Windows aplikacija, bez administratorskih privilegija.

MelonLoader je zaseban projekat LavaGang; paket se preuzima direktno sa [zvanične GitHub v0.7.3 objave](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.3). Wrench Menu DLL je ugrađen iz ove fascikle.
