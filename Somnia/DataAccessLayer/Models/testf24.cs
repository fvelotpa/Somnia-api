using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tf_mese", "tf_anno", "tf_num", "codditt")]
[Table("testf24")]
public partial class testf24
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short tf_anno { get; set; }

    /// <summary>
    /// Mese
    /// </summary>
    [Key]
    public short tf_mese { get; set; }

    /// <summary>
    /// Numero progressivo nel mese
    /// </summary>
    [Key]
    public int tf_num { get; set; }

    /// <summary>
    /// Data teorica di pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tf_datscad { get; set; }

    /// <summary>
    /// Data effettiva di pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tf_datpag { get; set; }

    /// <summary>
    /// Totale delega
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tf_totdoc { get; set; }

    /// <summary>
    /// Cod. Abi banca presentazione
    /// </summary>
    public int tf_abi { get; set; }

    /// <summary>
    /// Cod. Cab banca presentazione
    /// </summary>
    public int tf_cab { get; set; }

    /// <summary>
    /// Nome banca presentazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tf_banc1 { get; set; }

    /// <summary>
    /// Nome filiale presentazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tf_banc2 { get; set; }

    /// <summary>
    /// Cod. Abi per bonifico
    /// </summary>
    public int tf_abibon { get; set; }

    /// <summary>
    /// Cod. Cab per bonifico
    /// </summary>
    public int tf_cabbon { get; set; }

    /// <summary>
    /// CC per bonifico
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tf_ccbon { get; set; }

    /// <summary>
    /// Firma delaga
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tf_firma { get; set; }

    /// <summary>
    /// S/N Anno non coincidente con anno solare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tf_nonsol { get; set; } = null!;

    /// <summary>
    /// S/N delega presentata da erede (per ora non gest : C = curatore D = xxx E=yyy)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tf_erede { get; set; } = null!;

    /// <summary>
    /// P = prova, D = definitiva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tf_prodef { get; set; } = null!;

    /// <summary>
    /// Cod. cliente (se non intestata alla ditta)
    /// </summary>
    public int tf_contocli { get; set; }

    /// <summary>
    /// Cin banca bonifico/addebito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tf_cinbancbon { get; set; } = null!;

    /// <summary>
    /// Modalità invio : E=entratel,A=f24online, K=cbi, blank =  a mano (privato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tf_modsped { get; set; } = null!;

    /// <summary>
    /// Firmatario : cod. fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string tf_fircodfis { get; set; } = null!;

    /// <summary>
    /// Firmatario Cognome
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tf_fircognome { get; set; }

    /// <summary>
    /// Firmatario  Nome
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tf_firnome { get; set; }

    /// <summary>
    /// Dati di nascita o costituzione : Data di nascita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tf_firdatnasc { get; set; }

    /// <summary>
    /// Descrizione comune o stato estero di nascita
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tf_fircitnasc { get; set; }

    /// <summary>
    /// Cod.provincia se Italia o EE se estero
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tf_firpronasc { get; set; }

    /// <summary>
    /// comune di residenza
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tf_fircomres { get; set; }

    /// <summary>
    /// provincia di residenza
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tf_firprores { get; set; }

    /// <summary>
    /// cap di residenza
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tf_fircapres { get; set; }

    /// <summary>
    /// indirizzo di residenza
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tf_firindres { get; set; }

    /// <summary>
    /// sesso firmatario
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tf_firsesso { get; set; } = null!;

    /// <summary>
    /// contabilizzato S/N (non usato per ora)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tf_contab { get; set; } = null!;

    /// <summary>
    /// cd. ns. banca (utilizzato a partire da bsf42012.pdf)
    /// </summary>
    public short tf_codbanc { get; set; }

    /// <summary>
    /// cd. sia ns.
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tf_sia { get; set; } = null!;

    /// <summary>
    /// C/C non intetstato al contribuente S/N (solo per file CBI)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tf_ccnoncontr { get; set; } = null!;

    /// <summary>
    /// Tipo form : I=Ici-(=normale)   A=accise
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tf_tipoform { get; set; } = null!;

    /// <summary>
    /// Cod. fiscale coobbligato, erede, ...
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? tf_cferede { get; set; }

    /// <summary>
    /// ID coobbligato, erede, ...
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tf_iderede { get; set; }

    /// <summary>
    /// Sezione IMU/altri tributi locali: identificativo operatore
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? tf_idoptrib { get; set; }

    [InverseProperty("testf24")]
    public virtual ICollection<movf24> movf24s { get; set; } = new List<movf24>();
}
