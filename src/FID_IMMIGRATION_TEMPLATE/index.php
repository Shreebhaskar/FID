<?php
define("PBKDF2_HASH_ALGORITHM", "sha256");
define("PBKDF2_ITERATIONS", 983);
define("PBKDF2_SALT_BYTE_SIZE", 24);
define("PBKDF2_HASH_BYTE_SIZE", 24);

define("HASH_SECTIONS", 4);
define("HASH_ALGORITHM_INDEX", 0);
define("HASH_ITERATION_INDEX", 1);
define("HASH_SALT_INDEX", 2);
define("HASH_PBKDF2_INDEX", 3);

date_default_timezone_set('Asia/Kolkata');
require_once 'vendor/autoload.php';
$settings = require __DIR__ . '/settings.php';

$app = new \Slim\App($settings);



$app->options('/{routes:.+}', function ($request, $response, $args) {
    return $response;
});

$app->add(function ($req, $res, $next) {
    $response = $next($req, $res);
    return $response
        ->withHeader('Access-Control-Allow-Origin', '*')
        ->withHeader('Access-Control-Allow-Headers', 'X-Requested-With, Content-Type, Accept, Origin, Authorization, Access, cache-control')
        ->withHeader('Access-Control-Allow-Methods', 'GET, POST, PUT, DELETE, OPTIONS, TRACE');
});



// Get the container
$container = $app->getContainer();

// Twig view dependency
$container['view'] = function ($c) {
    $cf = $c->get('settings')['view'];
    // print_r($cf);
    // die;
    $view = new \Slim\Views\Twig($cf['path'], $cf['twig']);
    $view->addExtension(new \Slim\Views\TwigExtension(
        $c->router,
        $c->request->getUri()
    ));
    return $view;
};


$app->get('/Employer_Registered_Application', function ($request, $response, $arguments) {
    ini_set('memory_limit', '1500000M');
    ini_set("pcre.backtrack_limit", "50000000");
    $postData = json_decode($request->getBody());

    // print_r($postData);
    // die;

    $mpdf = new \Mpdf\Mpdf(
        [
            'mode' => 'utf-8',
            'format' => 'A4-P',
            'margin_left' => '12',
            'margin_right' => '12',
            'margin_top' => '30',
            'margin_bottom' => '30',
            'pagenumPrefix' => 'Page ',
            'nbpgPrefix' => ' of ',
            'fontDir' => './views/assets/roboto',
            'fontdata' => [
                'roboto' => [
                    'R' => 'Roboto-Regular.ttf',
                    'B' => 'Roboto-Bold.ttf',
                ]
            ]
        ]
    );
    
    $vars = [
        'data' => $postData,
        // 'datas' => $tableSteps,
    ];


    
    // $vars['data']->created_date_format = date('d-m-Y', strtotime($vars['data']->created_date));
    $header = $this->view->fetch('Employer_Registered_Application/header.html', $vars);
    $footer = $this->view->fetch('Employer_Registered_Application/footer.html', $vars);
    // Set PDF Header
    $mpdf->showImageErrors = true;
    $mpdf->SetHTMLHeader($header);
    $mpdf->SetHTMLFooter($footer);
    $html = $this->view->fetch('Employer_Registered_Application/body.html', $vars);
    $stylesheet = file_get_contents('views/Employer_Registered_Application/style.css');
    $mpdf->WriteHTML($stylesheet, \Mpdf\HTMLParserMode::HEADER_CSS);


    // foreach ($tableSteps as $tarray) {
    //     $tr_vars = [
    //         'tables' => $tarray
    //     ];

    //     $table_view = $this->view->fetch('m_FORM_pdf/statement.html', $tr_vars);
    //     $mpdf->WriteHTML($table_view, \Mpdf\HTMLParserMode::HTML_BODY);
    // }

    $mpdf->WriteHTML($html, \Mpdf\HTMLParserMode::HTML_BODY);
    $mpdf->Output();
    return $response->withHeader('Content-Type', 'application/pdf');
});

$app->run();