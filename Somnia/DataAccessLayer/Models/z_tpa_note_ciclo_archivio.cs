using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("z_tpa_note_ciclo_archivio")]
public partial class z_tpa_note_ciclo_archivio
{
    [Key]
    public int progr { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ditta { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codice { get; set; }

    public int? seq { get; set; }

    [StringLength(6000)]
    [Unicode(false)]
    public string? at_note { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? n1 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? n2 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? n3 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_ora { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }
}
