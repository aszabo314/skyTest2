namespace testy2

open FSharp.Data.Adaptive

open Aardvark.Base
open Aardvark.Rendering
open Aardvark.UI
open Aardvark.UI.Primitives

open testy2.Model

type Message =
    | CameraMessage of FreeFlyController.Message

module App =


    let update (m : Model) (msg : Message) =
        match msg with

        | CameraMessage msg ->
            { m with cameraState = FreeFlyController.update m.cameraState msg }

    let view (m : AdaptiveModel) =
        let frustum =
            Frustum.perspective 90.0 0.1 500.0 1.0 |> AVal.constant
        let att =
            [ style "position: fixed; left: 0; top: 0; width: 100%; height: 100%" ]
        let render =
            FreeFlyController.controlledControlWithClientValues
                m.cameraState
                CameraMessage
                frustum
                (AttributeMap.ofList att)
                RenderControlConfig.standard
                (fun cv -> Sg.sg m cv)

        body [] [
            render
            div [style "position: fixed; left: 20px; top: 20px"] [
            ]
        ]

    let app : App<Model, AdaptiveModel, Message> =
        {
            initial = Model.initial
            update = update
            view = view
            threads = fun m -> m.cameraState |> FreeFlyController.threads |> ThreadPool.map CameraMessage
            unpersist = Unpersist.instance
        }