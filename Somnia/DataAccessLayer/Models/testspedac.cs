using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ta_anno", "ta_progr", "ta_riga")]
[Table("testspedac")]
public partial class testspedac
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ta_anno { get; set; }

    /// <summary>
    /// ID progressivo
    /// </summary>
    [Key]
    public int ta_progr { get; set; }

    /// <summary>
    /// ID riga
    /// </summary>
    [Key]
    public int ta_riga { get; set; }

    /// <summary>
    /// Tipork fattura di acconto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ta_tipork { get; set; } = null!;

    /// <summary>
    /// Anno fattura di acconto
    /// </summary>
    public short ta_annoac { get; set; }

    /// <summary>
    /// Serie fattura di acconto
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ta_serie { get; set; } = null!;

    /// <summary>
    /// Numero fattura di acconto
    /// </summary>
    public int ta_numdoc { get; set; }

    /// <summary>
    /// Primo acconto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ta_primoacc { get; set; } = null!;
}
