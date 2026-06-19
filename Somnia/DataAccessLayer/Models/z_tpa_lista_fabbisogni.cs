using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_lista_fabbisogni")]
public partial class z_tpa_lista_fabbisogni
{
    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codice_distinta { get; set; }

    public int? num_odl { get; set; }

    public int? anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? serie { get; set; }

    public int? riga { get; set; }

    public int? qta { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_rif { get; set; }

    public int? livello { get; set; }
}
