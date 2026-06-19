using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "di_tipo", "di_anno", "di_numero")]
[Table("TTDICHINT")]
public partial class TTDICHINT
{
    /// <summary>
    /// instid
    /// </summary>
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// tipo soggetto (C=cli., F=forn.)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string di_tipo { get; set; } = null!;

    /// <summary>
    /// anno dich.
    /// </summary>
    [Key]
    public short di_anno { get; set; }

    /// <summary>
    /// numero dich.
    /// </summary>
    [Key]
    public int di_numero { get; set; }

    /// <summary>
    /// data emissione lettera
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime di_dataemis { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime di_datainval { get; set; }

    /// <summary>
    /// data scadenza lettera
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime di_datascad { get; set; }

    /// <summary>
    /// revocata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string di_revocata { get; set; } = null!;

    /// <summary>
    /// data di revoca
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? di_datarevoca { get; set; }

    /// <summary>
    /// codice soggetto
    /// </summary>
    public int di_conto { get; set; }

    /// <summary>
    /// tipo dichiarazione (1=op.singola, 2=fino a importo, 3=periodica)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string di_tipodich { get; set; } = null!;

    /// <summary>
    /// descr. operazione 
    /// </summary>
    [Unicode(false)]
    public string? di_desope { get; set; }

    /// <summary>
    /// numero dich. del cliente
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? di_clinum { get; set; }

    /// <summary>
    /// data dich. del cliente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? di_clidata { get; set; }

    /// <summary>
    /// data plafond
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? di_dataplaf { get; set; }

    /// <summary>
    /// importo massimo plafond
    /// </summary>
    [Column(TypeName = "money")]
    public decimal di_impmaxplaf { get; set; }

    /// <summary>
    /// chiusa (solo se operaz. singola)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string di_chiusa { get; set; } = null!;

    /// <summary>
    /// ricevuta telematica
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? di_rictel { get; set; }

    /// <summary>
    /// status telematico (N=non inviato, I =inviato, R=assegnato ricevuta)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string di_statustel { get; set; } = null!;

    /// <summary>
    /// id. invio telematico (interno)
    /// </summary>
    public int di_idtel { get; set; }

    /// <summary>
    /// prot. invio telematico
    /// </summary>
    [StringLength(23)]
    [Unicode(false)]
    public string? di_prottel { get; set; }

    /// <summary>
    /// integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string di_integr { get; set; } = null!;

    /// <summary>
    /// Descrizione merce
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? di_desmerce { get; set; }

    /// <summary>
    /// File PDF dichiarazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? di_filedic { get; set; }
}
