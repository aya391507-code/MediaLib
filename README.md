# MediaLib

Gestion de bibliothèque : ASP.NET Core Web API et Blazor WebAssembly (.NET 10).

## Prérequis
- SDK .NET 10 et Visual Studio
- SQL Server LocalDB

## Lancer le projet
1. Ouvrir `MediaLib.sln`.
2. Clic droit sur `MediaLib.Api` > Gérer les secrets utilisateur :
   ```json
   {
     "Jwt": {
       "Issuer": "MediaLib.Api",
       "Audience": "MediaLib.Web",
       "Key": "votre clé secrète d'au moins 32 caractères"
     }
   }
   ```
3. Démarrer `MediaLib.Api` et `MediaLib.Web` avec le profil https.
   La base et les données de test sont créées au premier lancement.

API : https://localhost:7192/scalar
Application : https://localhost:7184

## Comptes de test (mot de passe : Test1234!)
- membre@medialib.tn
- bibliothecaire@medialib.tn
- admin@medialib.tn

## Stockage des jetons
Les jetons sont gardés dans `sessionStorage`.
- CSRF : risque écarté, le jeton est envoyé dans l'en-tête Authorization et non par cookie.
- XSS : un script injecté pourrait lire les jetons. Protections : encodage
  automatique de Blazor, access token de 15 minutes, refresh token à usage
  unique et révocable.
- Une alternative plus protectrice contre le vol par script serait un cookie
  HttpOnly, qui demande alors une protection CSRF.

## Auteur
Aya Ali, 3e GL, 2026
