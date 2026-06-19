using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "ccl_anno", "ccl_proga")]
[Table("TTCCOELED")]
public partial class TTCCOELED
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ccl_anno { get; set; }

    /// <summary>
    /// Progressivo all&apos;interno dell&apos;anno
    /// </summary>
    [Key]
    public short ccl_proga { get; set; }

    /// <summary>
    /// Flag per indicare che la pratica deve essere stampata o generato il telematico (0 = No; 1 = Si)
    /// </summary>
    public short? ccl_flgyes { get; set; }

    /// <summary>
    /// Codice Relativo di ricerca Ditta
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string ccl_codr { get; set; } = null!;

    /// <summary>
    /// Denominazione Ditta
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string ccl_den1 { get; set; } = null!;

    /// <summary>
    /// Descrizione Pratica
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ccl_desc { get; set; } = null!;

    /// <summary>
    /// Note Generali (esito generazione telematico)
    /// </summary>
    [Unicode(false)]
    public string? ccl_note { get; set; }
}
