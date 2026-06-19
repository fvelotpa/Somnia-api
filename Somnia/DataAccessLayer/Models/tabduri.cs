using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati sezionali IVA
/// </summary>
[PrimaryKey("codditt", "tb_utipreg", "tb_unumreg", "tb_anno")]
[Table("tabduri")]
public partial class tabduri
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo Registro
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_utipreg { get; set; } = null!;

    /// <summary>
    /// Numero registro
    /// </summary>
    [Key]
    public short tb_unumreg { get; set; }

    /// <summary>
    /// anno iva
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string tb_durifiller { get; set; } = null!;

    /// <summary>
    /// Data ultima registrazione PN
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_udatreg { get; set; }

    /// <summary>
    /// Numero ultima registrazione PN
    /// </summary>
    public int tb_unureg { get; set; }

    /// <summary>
    /// Serie ultimo documento/protocollo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_ualfdoc { get; set; } = null!;

    /// <summary>
    /// Numero ultimo documento/protocollo
    /// </summary>
    public int tb_unumpro { get; set; }

    /// <summary>
    /// numero ultima pagina del registro
    /// </summary>
    public int tb_unumpag { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_uintrac { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_uagric { get; set; } = null!;

    /// <summary>
    /// Cod. attività iva di cui il registro fa parte
    /// </summary>
    public short tb_ucodatti { get; set; }

    /// <summary>
    /// descriz. registro iva
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desduri { get; set; }

    /// <summary>
    /// cod. destinazione (indirizzo) associato
    /// </summary>
    public int tb_ucoddest { get; set; }

    /// <summary>
    /// estrazione dati (sparito)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_uestrdat { get; set; }

    /// <summary>
    /// relazione serie/n.doc - serie-n.prot ( 0=svincolati/1=coincidenti )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoprot { get; set; } = null!;

    /// <summary>
    /// controlla/proponi serie protocollo  (0=no verifica/1=1 numerazione/2=2 numerazioni /3=3 numerazioni )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tiponume { get; set; } = null!;

    /// <summary>
    /// Serie prot. fatture (prima serie)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_serfatt { get; set; } = null!;

    /// <summary>
    /// Serie prot. note accredito (seconda serie)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_sernoac { get; set; } = null!;

    /// <summary>
    /// Serie prot. note addebito (terza serie)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_sernoad { get; set; } = null!;

    /// <summary>
    /// Controllo serie documento  (S/N) (se S, controlla che esista la serie in tabnuma)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flvenesd { get; set; } = null!;

    /// <summary>
    /// Fattura figurativa (riepilogativa di corrispettivi)  (S/N) 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ftfig { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_ioss { get; set; } = null!;

    [ForeignKey("codditt, tb_anno")]
    [InverseProperty("tabduris")]
    public virtual anaziva anaziva { get; set; } = null!;
}
