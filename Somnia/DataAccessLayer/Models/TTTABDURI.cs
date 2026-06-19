using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "tb_utipreg", "tb_unumreg", "tb_anno")]
[Table("TTTABDURI")]
public partial class TTTABDURI
{
    [Key]
    public int instid { get; set; }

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
    /// estrazione dati
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_uestrdat { get; set; }

    /// <summary>
    /// tipo protocollo (....)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoprot { get; set; } = null!;

    /// <summary>
    /// tipo numerazione (1=....)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tiponume { get; set; } = null!;

    /// <summary>
    /// Serie fatture
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_serfatt { get; set; } = null!;

    /// <summary>
    /// Serie note accredito
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_sernoac { get; set; } = null!;

    /// <summary>
    /// Serie note addebito
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_sernoad { get; set; } = null!;

    /// <summary>
    /// Se registro vendite ed operaz.esig.differita : protocollatura come da parametri ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flvenesd { get; set; } = null!;
}
