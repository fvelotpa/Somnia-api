using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Ordini/impegni scontrino RET (testata)
/// </summary>
[PrimaryKey("tds_numdoc", "tds_anno", "tds_serie", "tds_tipork", "codditt")]
[Table("testords")]
public partial class testord1
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tds_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short tds_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tds_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int tds_numdoc { get; set; }

    /// <summary>
    /// Data scontrino
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tds_datsco { get; set; }

    /// <summary>
    /// num. scontrino
    /// </summary>
    public int tds_numsco { get; set; }

    /// <summary>
    /// Chiusura cassa (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tds_chiusca { get; set; }

    /// <summary>
    /// Data chiusura cassa
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tds_datchi { get; set; }

    /// <summary>
    /// Nome operatore (= nome identificativo della cassa)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tds_opnome { get; set; } = null!;

    /// <summary>
    /// progressivo globale scontrino
    /// </summary>
    public int tds_progrgl { get; set; }

    /// <summary>
    /// numero scontrino sull&apos;ECR
    /// </summary>
    public int tds_numscoecr { get; set; }
}
