using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Documenti Car./Scar. Magazzino scontrino RET (testata)
/// </summary>
[PrimaryKey("tms_numdoc", "tms_anno", "tms_serie", "tms_tipork", "codditt")]
[Table("testmags")]
public partial class testmag1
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
    public string tms_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short tms_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tms_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int tms_numdoc { get; set; }

    /// <summary>
    /// Data scontrino
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tms_datsco { get; set; }

    /// <summary>
    /// num. scontrino
    /// </summary>
    public int tms_numsco { get; set; }

    /// <summary>
    /// Chiusura cassa (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? tms_chiusca { get; set; }

    /// <summary>
    /// Data chiusura cassa
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tms_datchi { get; set; }

    /// <summary>
    /// Nome operatore (= nome identificativo della cassa)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tms_opnome { get; set; } = null!;

    /// <summary>
    /// progressivo globale scontrino
    /// </summary>
    public int tms_progrgl { get; set; }

    /// <summary>
    /// numero scontrino sull&apos;ECR
    /// </summary>
    public int tms_numscoecr { get; set; }
}
