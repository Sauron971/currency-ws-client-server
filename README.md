# WebSocket Learning

The WebSocketGraphApp application (hereinafter referred to as GraphApp) sends generated currency data via a websocket to the WebSocketAverageApp application (hereinafter referred to as AverageApp). AverageApp stores the history of received currency data and sends the average value of this history for all currencies. GraphApp receives the average value and draws a currency chart. Both applications are simultaneously each other's websocket server and client.
