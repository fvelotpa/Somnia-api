using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("salva_actlog_31012026")]
public partial class salva_actlog_31012026
{
    [StringLength(20)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int al_progr { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string al_nomogglog { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string al_nomtab { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string al_tipoogglog { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string al_tabprim { get; set; } = null!;

    [Unicode(false)]
    public string? al_desogglog { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime al_data { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string al_opnome { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string al_nomprog { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string al_tipoop { get; set; } = null!;

    [Unicode(false)]
    public string? al_key { get; set; }

    [Unicode(false)]
    public string? al_dati { get; set; }

    public int al_progrpadr { get; set; }

    public int al_conto { get; set; }

    public int al_codlead { get; set; }

    public int al_organig { get; set; }

    public int al_codanag { get; set; }

    public short al_codcage { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? al_azienda { get; set; }

    public int al_codobi { get; set; }
}
