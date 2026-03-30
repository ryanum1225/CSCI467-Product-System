<?php
$host = "blitz.cs.niu.edu";
$port = "3306";
$user = "student";
$password = "student";
$dbname = "csci467";

$dsn = "mysql:host=$host;port=$port;dbname=$dbname";

try {
    $pdo = new PDO("mysql:host=$host;port=$port;dbname=$dbname", $user, $password);
    $pdo->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
} catch (PDOException $e) {
    die("Connection failed: " . $e->getMessage());
}

?>