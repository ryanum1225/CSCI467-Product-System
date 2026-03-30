<?php
header("Content-Type: application/json");
include 'db.php';

$method = $_SERVER['REQUEST_METHOD'];
$input = json_decode(file_get_contents('php://input'), true);

switch($method)
{
    case 'GET':
        handleGet($pdo);
        break;
    default:
        echo json_encode(['message' => 'Invalid request method']);
        break;
}

// Function to handle getting either one part or all parts.
function handleGet($pdo)
{
    if(isset($_GET['number']))
    {
        $number = $_GET['number'];
        $stmt = $pdo->prepare("SELECT * FROM parts WHERE number=?");
        $stmt->execute([$number]); 
        $user = $stmt->fetch();
        echo json_encode($user);
    }
    else 
    {
        $sql = "SELECT * FROM parts";
        $stmt = $pdo->prepare($sql);
        $stmt->execute();
        $result = $stmt->fetchAll(PDO::FETCH_ASSOC);
        echo json_encode($result);
    }
}

?>