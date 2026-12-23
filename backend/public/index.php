<?php

header('Content-Type: application/json; charset=utf-8');

echo json_encode([
    'application' => 'TIAT Monitor API',
    'status' => 'online',
    'version' => '1.0.0'
]);