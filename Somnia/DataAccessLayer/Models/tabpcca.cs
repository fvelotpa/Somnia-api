using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi di piano dei conti
/// </summary>
[Table("tabpcca")]
public partial class tabpcca
{
    /// <summary>
    /// Codice PDC
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcca { get; set; } = null!;

    /// <summary>
    /// Descrizione PDC
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_despcca { get; set; }

    /// <summary>
    /// Struttura S=CCCMMSSSS o A=CCMMSSSSS B=MMMSSSSSS C=CCMSSSSSS D=CCCMSSSSS &apos;NON GEST
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_struttura { get; set; } = null!;
}
