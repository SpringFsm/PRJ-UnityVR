# Fruit Ninja VR — suivi du TP, partie 1

Document de travail établi à partir de l'inspection des fichiers du projet le 24 novembre 2026. Les résultats d'exécution et de build ne sont pas présumés : ils doivent être renseignés après les essais sur les machines et casques concernés.

## Projet et configuration

- Équipe indiquée dans le README : Fabio Malta, Nicolas Porot, Matéo Biaut et Benjamin Joannard.
- Éditeur déclaré par le projet : Unity `6000.4.2f1`.
- Rendu : URP, avec assets distincts PC et mobile. L'asset mobile est utilisé par la qualité Android et son render scale est réglé à `0.9`.
- Packages : XR Interaction Toolkit `3.4.0`, XR Plug-in Management `4.5.2`, OpenXR `1.16.1`, Input System `1.19.0`, URP `17.4.0`.
- Scènes de build, dans l'ordre : `MainMenu`, puis `PlayScene`.
- Identifiants d'application : `com.efrei.fruitninjavr` (Android), `com.efrei.fruitninjavr.pcvr` (Windows).
- Android : minimum API 29, API cible automatique, ARM64 seul, IL2CPP. Aucun keystore ni mot de passe n'est stocké dans le projet.
- XR : OpenXR configuré pour Standalone et Android ; chargement automatique du gestionnaire XR activé. Les profils Oculus Touch et Meta Quest sont activés pour Android.

## État hérité de S7 et changements de cette partie

| Élément | État dans les fichiers inspectés | Changement de cette partie |
|---|---|---|
| Menu et scènes | Menu et partie présents ; deux scènes dans la liste de build | Ordre conservé et documenté |
| Sabres et coupe | Prefab Player avec deux mains et deux scripts de coupe | Le point de contact est transmis au feedback de coupe |
| Fruits, bombes, score et vies | Canons, fruits, bombes, score en combo et pénalités présents | Effets plateforme déclenchés au point de coupe |
| Effet de fruit | Prefab de particules JuiceFx déjà utilisé | Variantes nommées PCVR et Quest ; particules Quest réduites à l'exécution |
| Effet de bombe | Prefab ExplosionFx déjà utilisé | Variantes nommées PCVR et Quest ; collisions et trails coupés sur Quest |
| XR Android | Configuration OpenXR et profils Quest incomplets dans les assets | Loader Android, lancement automatique, profils Touch/Quest activés |
| Paramètres de publication | Valeurs de template Unity, minimum API 25 | Identifiants dédiés et minimum API 29 |
| Entraînement, volume, classement, sauvegarde JSON | Non repérés dans les scripts/scènes inspectés | À traiter comme absents tant qu'un contrôle dans l'éditeur ne les confirme pas |

## Effets et choix Quest

Les préfabriqués sont dans `Assets/Prefabs/Fx` : `JuiceFx_PC_VR`, `JuiceFx_Quest`, `ExplosionFx_PC_VR` et `ExplosionFx_Quest`. Les fruits et bombes référencent les deux versions ; la plateforme Android sélectionne Quest et les autres builds sélectionnent PCVR. Le code Quest plafonne chaque système à 16 particules, réduit la durée de vie à 65 %, divise les bursts par trois, et désactive émission continue, collisions et trails. Les versions PCVR gardent les paramètres originaux.

Ces paramètres sont des choix de départ à mesurer en situation réelle. Les préfabriqués Quest reprennent la configuration visuelle d'origine ; leur budget est réduit au moment du déclenchement. Aucune capture comparative ni mesure de FPS n'a encore été prise.

## Essais à effectuer et résultats

| Vérification | Windows PCVR | Quest autonome |
|---|---|---|
| Build et lancement hors éditeur | Non effectué | Non effectué |
| Tracking casque et contrôleurs | Non effectué | Non effectué |
| Coupe des fruits, score, combo et vies | Non effectué | Non effectué |
| Bombe, pénalité et effet | Non effectué | Non effectué |
| Menus et lisibilité | Non effectué | Non effectué |
| Fluidité, outil et conditions de mesure | Non mesuré | Non mesuré |

Matériel, runtime OpenXR PC, version Android SDK/NDK, logs, captures, durées de chargement, FPS et problèmes rencontrés : à compléter après les essais. Le test Quest doit être fait avec l'APK installé et lancé de façon autonome ; Quest Link seul ne valide pas le build autonome.

## Livrables restant à produire après les essais

1. Build Windows complet, puis archive ZIP du dossier complet.
2. APK installé et vérifié sur le casque Quest.
3. Analyse de l'APK avec Android Studio APK Analyzer : taille, catégories principales, `assets/bin/Data` et `libil2cpp.so` lorsqu'ils sont présents, avec captures.
4. Comparaison de la taille APK, de l'archive Windows et du dossier Windows non compressé.
5. Rapport PDF final intégrant les résultats réels, les captures et les difficultés.

