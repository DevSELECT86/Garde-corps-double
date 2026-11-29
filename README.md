# Garde-corps double v1.2

![Capture d'écran de l'application](<Capture d'écran 2026-11-29 222003.png>)

Application Windows Forms (.NET Framework 4.7.2) pour aider au calcul de répartition des barreaux d’un garde-corps double.

## Fonctionnalités

- Saisie des cotes principales (A1, A2, A3, A4, A5, B5, B1, TOTAL)
- Définition d’une valeur maximale entre barreaux (par défaut : 110)
- Calcul automatique de :
  - l’**écart optimal** (EA)
  - le **nombre de barreaux**
  - les valeurs dérivées affichées sur le schéma
- Validation des champs numériques avant activation du bouton **ACTION**

## Technologies

- C#
- Windows Forms
- .NET Framework 4.7.2
- Visual Studio

## Prérequis

- Windows
- Visual Studio (avec le développement .NET desktop)
- .NET Framework 4.7.2 Targeting Pack

## Lancer le projet

1. Ouvrir `Garde-corps doubles.slnx` dans Visual Studio.
2. Définir le projet **Garde-corps doubles** en projet de démarrage.
3. Compiler puis exécuter (`F5` ou `Ctrl+F5`).

## Utilisation

1. Renseigner toutes les cases blanches de l’interface.
2. Vérifier la valeur max entre barreaux (champ « norme 110 max »).
3. Cliquer sur **ACTION (ou Entrée)**.
4. Lire les résultats calculés sur le schéma et la ligne **Nombre de barreaux**.

## Logique de calcul (résumé)

L’application teste un nombre de barreaux de **4 à 100** et calcule :

```text
EA = (TOTAL - A1 - B1 - (A5 + B5) - A3*A4 - nombre*A2) / (nombre + A4 + 2)
```

Puis elle conserve la solution valide qui :

- respecte `EA > 0`
- respecte `EA < valeur_max`
- est la plus proche de la valeur max autorisée

## Notes

- Les entrées doivent être numériques.
- Si aucune solution valide n’est trouvée, un message d’erreur est affiché.
- L’application est orientée métier et dépend du schéma fourni dans l’interface.
