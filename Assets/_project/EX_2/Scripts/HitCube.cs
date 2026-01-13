using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Unity.Mathematics;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class HitCube : MonoBehaviour
{
    [Header("Force Settings")]
    [SerializeField] private float _hitForce = 5;
    [SerializeField] private float _rayDistance = 100;
    [SerializeField] private LayerMask _targetLayer;

    [Header("Bullet Hole Settings")]
    [SerializeField] private GameObject _bulletHolePrefab;
    [SerializeField] private float _holeSize = 0.25f; // Prima 0.5 non workava, cosi meta' della meta' del cubo non fa uscire meta' crackhole fuori
    [SerializeField] private float _offset = 0.001f; // Fix dello z-fighting
    [SerializeField] private float _halfCube = 0.5f; // Mezzo lato di un cubo in questo caso in scala 1,1,1 (Perche va da -0,5 a 0,5 dato il pivot centrale)

    private void Update()
    {
        HitTargetPoint();
    }

    private void HitTargetPoint()
    {
        if (Input.GetMouseButtonDown(0)) // SE quando clicco il MOUSE SX
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition); // Raggio dalla camera al punto mouse

            Debug.DrawRay(ray.origin, ray.direction * _rayDistance, Color.red, 1f); // Mirino temporaneo

            if (Physics.Raycast(ray, out RaycastHit hit, _rayDistance, _targetLayer)) // Raycast per Hit Check
            {
                Rigidbody _rb = hit.collider.GetComponent<Rigidbody>(); // RB dell'oggetto colpito

                if (_rb) // != null
                {

                    // Lavoro in locale ovvero in riferimento al cubo e le sue coordinate
                    Transform cube = hit.collider.transform; // Prendo il transform dell'oggetto colpito dal raycast e lo salvo in Transform cube
                    Vector3 localSpace = cube.InverseTransformPoint(hit.point); // Converto il punto di impatto hit.point allo spazio LOCALE
                    Vector3 _hitFace = cube.InverseTransformDirection(hit.normal); // In riferimento alla normale (direzione) [LUCA'S HINT]
                    // Vector3 relative

                    // Voglio capire quale componente normal e' la dominante in base ai valori assoluti delle coordinate (X) ignorando segno
                    // Capiamo quindi se abbiamo colpito una faccia del cubo orientata sull'asse X (Destra/Sinistra)
                    if (Mathf.Abs(_hitFace.x) > Mathf.Abs(_hitFace.y) && Mathf.Abs(_hitFace.x) > Mathf.Abs(_hitFace.z))
                    {
                        // Clamp tenendo conto della dimensione del crackhole
                        localSpace.y = Mathf.Clamp(localSpace.y, -_halfCube + _holeSize, _halfCube - _holeSize); // - bordo inferiore + bordo superiore
                        localSpace.z = Mathf.Clamp(localSpace.z, -_halfCube + _holeSize, _halfCube - _holeSize); // Aggiungendo e sottraendo _holeSize lascio margine impedendo l'uscita
                        // -_halfCube + _holeSize limite minimo
                        // _halfCube - _holeSize limite massimo

                        // Se la normale punta verso +X metto il crackhole sulla faccia +X
                        // Se la normale punta verso -X metto il crackhole sulla faccia -X
                        if (_hitFace.x > 0f)
                            localSpace.x = _halfCube;
                        else
                            localSpace.x = -_halfCube;
                    }
                    // Stessa cosa in Y (Sopra/Sotto)
                    else if (Mathf.Abs(_hitFace.y) > Mathf.Abs(_hitFace.x) && Mathf.Abs(_hitFace.y) > Mathf.Abs(_hitFace.z))
                    {
                        localSpace.x = Mathf.Clamp(localSpace.x, -_halfCube + _holeSize, _halfCube - _holeSize);
                        localSpace.z = Mathf.Clamp(localSpace.z, -_halfCube + _holeSize, _halfCube - _holeSize);

                        if (_hitFace.y > 0f)
                            localSpace.y = _halfCube;
                        else
                            localSpace.y = -_halfCube;
                    }
                    // Stessa cosa in Z (Avanti/Dietro)
                    else
                    {
                        localSpace.x = Mathf.Clamp(localSpace.x, -_halfCube + _holeSize, _halfCube - _holeSize);
                        localSpace.y = Mathf.Clamp(localSpace.y, -_halfCube + _holeSize, _halfCube - _holeSize);

                        if (_hitFace.z > 0f)
                            localSpace.z = _halfCube;
                        else
                            localSpace.z = -_halfCube;
                    }

                    // Torno in global space dalla local space localspace
                    Vector3 finalPoint = cube.TransformPoint(localSpace);
                    finalPoint += hit.normal * _offset; // z-fighting, mandengo posizione corretta con micro spostamento verso esterno tramite variabile

                    // Rotazione verso la faccia
                    Vector3 toGlobal = cube.TransformDirection(_hitFace); // Normale riportata in global per orientare il crackhole
                    Quaternion qRotation = Quaternion.LookRotation(-toGlobal); // crackhole rivolto verso l'esterno della faccia

                    // Instanzia crackHole e setta in child del cube
                    GameObject cHole = Instantiate(_bulletHolePrefab, finalPoint, qRotation);
                    cHole.transform.SetParent(cube);

                    _rb.AddForceAtPosition(ray.direction * _hitForce, hit.point, ForceMode.Impulse); // Forza applicata alla fine di tutto
                }
            }
        }
    }
}

//if (_rb) // != null
//{
//    // Applico la forza nel punto esatto (Impulso per colpo secco)
//    _rb.AddForceAtPosition(ray.direction * _hitForce, hit.point, ForceMode.Impulse);

//   Collider collider = hit.collider; // Prendo il collider del cube hittato con RayCast utilizzando hit che contiene tutte le info
//   Bounds bounds = collider.bounds; // Il contenitore 3D che ha i valori limite estremi del cubo 

//    // Clamp del punto hit nei limiti del cubo
//    // Assicurandomi che non vada oltre i valori limite min e max del cubo per ogni asse
//    // Il punto non puo andare oltre i limiti dei tre assi
//    float x = Mathf.Clamp(hit.point.x, bounds.min.x, bounds.max.x);
//    float y = Mathf.Clamp(hit.point.y, bounds.min.y, bounds.max.y);
//    float z = Mathf.Clamp(hit.point.z, bounds.min.z, bounds.max.z);

//    Vector3 endPoint = new Vector3(x, y, z); // Mi prendo il punto nuovo con le coordinate "corrette" 

//    Quaternion qRotation = Quaternion.LookRotation(hit.normal); // Setto una rotazione verso la faccia colpita prima di istanziare

//    // Istanzio il mio crackhole basandomi su prefab, nuove coordinate e rotazione stabilita
//    GameObject cHole = Instantiate(_bulletHolePrefab, endPoint, qRotation); 

//    cHole.transform.SetParent(hit.collider.transform); // Il mio crackedhole diventa figlio del cubo seguendo ogni suo movimento 
//}

//--------------------------------------------------------------------------------------------------------------------


//Transform cube = hit.collider.transform; // Mi prendo il transform del cubo colpito

//Vector3 localSpace = cube.InverseTransformPoint(hit.point); // E lo utilizzo per convertire hit.point nello spazio locale

//Vector3 halfLocal = cube.localScale * _localScale; // Dimezzo size locale per i limiti clamp -half.x a +half.x ecc

//Vector3 faceHit = hit.normal; // Determino la faccia colpita grazie alla normale della superfice di impatto (perpendicolare alla Faccia hittata)

//  Voglio capire quale componente normal e' la dominante in base ai valori assoluti delle coordinate (X)
