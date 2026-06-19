using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ttn_nodoid", "instid", "codditt")]
[Table("TTFLDONOD")]
public partial class TTFLDONOD
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// progr ass. dal programma
    /// </summary>
    [Key]
    public int ttn_nodoid { get; set; }

    /// <summary>
    /// tipo rk (doc e ordini)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttn_tipork { get; set; } = null!;

    /// <summary>
    /// anno doc (doc e ordini)
    /// </summary>
    public short ttn_anno { get; set; }

    /// <summary>
    /// serie doc (doc e ordini)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ttn_serie { get; set; } = null!;

    /// <summary>
    /// num doc (doc e ordini)
    /// </summary>
    public int ttn_numero { get; set; }

    /// <summary>
    /// cliente o fornitore
    /// </summary>
    public int ttn_conto { get; set; }

    /// <summary>
    /// desc cliente /fornitore
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ttn_desconto { get; set; }

    /// <summary>
    /// data reg (solo p.nota)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ttn_datreg { get; set; }

    /// <summary>
    /// num reg. (solo p nota)
    /// </summary>
    public int ttn_numreg { get; set; }

    /// <summary>
    /// n. riga (p.nota)
    /// </summary>
    public int ttn_rigareg { get; set; }

    /// <summary>
    /// anno partita (solo p.nota e scadenziario)
    /// </summary>
    public short ttn_annpar { get; set; }

    /// <summary>
    /// alfa partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ttn_alfpar { get; set; } = null!;

    /// <summary>
    /// num partita (solo p.nota e scadnziario)
    /// </summary>
    public int ttn_numpar { get; set; }

    /// <summary>
    /// n. rata (solo scadenze)
    /// </summary>
    public short ttn_numrata { get; set; }

    /// <summary>
    /// note da visualizzare
    /// </summary>
    [Unicode(false)]
    public string? ttn_note { get; set; }

    /// <summary>
    /// livello (0=centrale -1 a monte +1 a valle)
    /// </summary>
    public short ttn_livello { get; set; }

    /// <summary>
    /// tipo oggetto : 1 = ordine/impegno 2 = ddt/fatture imm altro 3=fatt. differiata 4 = reg. contabile 5 =scadenze
    /// </summary>
    public short ttn_tipoogg { get; set; }

    /// <summary>
    /// ordinamento  dell&apos;ogg. all&apos;interno del livello (base 1)
    /// </summary>
    public short ttn_order { get; set; }

    /// <summary>
    /// attributo per disegno grafico (da vedere..) (es. colore oggetto)
    /// </summary>
    public int ttn_attrib { get; set; }
}
