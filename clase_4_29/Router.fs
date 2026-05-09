module App.Router

open App.Types
open App.Menu
open App.Rock
open App.Monster
open App.Saludo

type RouterState =
| ShowingMenu
| ShowingRock
| ShowingMonster
| ShowingSaludo
| Terminated

let commands = [|
    NewRockSim, "Simulacion de Roca"
    NewMonsterSim, "Simulacion de Monstruo"
    NewSaludo, "Modulo de Saludo"
    Exit, "Salir"
|]

let initialState = ShowingMenu

let rec mainLoop state =
    match state with
    | ShowingMenu ->
        let cmd = Menu.mostrar 20 10 commands
        match cmd with
        | NewRockSim -> ShowingRock
        | NewMonsterSim -> ShowingMonster
        | NewSaludo -> ShowingSaludo
        | Exit -> Terminated
    | ShowingRock ->
        Rock.mostrar()
        ShowingMenu
    | ShowingMonster ->
        Monster.mostrar()
        ShowingMenu
    | ShowingSaludo ->
        Saludo.mostrar()
        ShowingMenu
    | Terminated ->
        Terminated
    |> fun s ->
        if s <> Terminated then
            mainLoop s

let mostrar() =
    initialState
    |> mainLoop