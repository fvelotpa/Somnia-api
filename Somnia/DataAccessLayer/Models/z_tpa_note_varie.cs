using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_note_varie")]
public partial class z_tpa_note_varie
{
    [StringLength(20)]
    [Unicode(false)]
    public string? ditta { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codice_articolo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tipo_nota { get; set; }

    public int? stampa_nota { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tipo_conto { get; set; }

    public double? cod_conto { get; set; }

    public int? seq { get; set; }

    [StringLength(6000)]
    [Unicode(false)]
    public string? annotazioni { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_ora { get; set; }
}
